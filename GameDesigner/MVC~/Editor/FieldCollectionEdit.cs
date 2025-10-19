#if (UNITY_STANDALONE || UNITY_ANDROID || UNITY_IOS || UNITY_WSA || UNITY_WEBGL) && UNITY_EDITOR
using Net.Helper;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using UnityEditor;
using UnityEditor.Callbacks;
using UnityEditorInternal;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace MVC.View
{
    public class FieldCollectionWindow : EditorWindow
    {
        internal static void Init(FieldCollection field)
        {
            GetWindow<FieldCollectionWindow>("字段收集器", true);
            FieldCollectionEntity.OnEnable(field);
        }

        private void OnEnable()
        {
            FieldCollectionEntity.LoadData();
        }

        private void OnDisable()
        {
            FieldCollectionEntity.OnDisable();
        }

        void OnGUI()
        {
            FieldCollectionEntity.OnDragGuiWindow();
            FieldCollectionEntity.OnDrawGUI();
        }
    }

    [CustomEditor(typeof(FieldCollection))]
    [CanEditMultipleObjects]
    public class FieldCollectionEdit : Editor
    {
        private FieldCollection self;

        private void OnEnable()
        {
            self = target as FieldCollection;
            if (!FieldCollectionEntity.IsLocked)
                FieldCollectionEntity.OnEnable(self);
        }

        private void OnDisable()
        {
            if (!FieldCollectionEntity.IsLocked)
                FieldCollectionEntity.OnDisable();
        }

        public override void OnInspectorGUI()
        {
            for (int i = 0; i < self.fields.Count; i++)
            {
                var field = self.fields[i];
                if (field.typeNames == null)
                    field.Update();
                if (field.enableLabel)
                    EditorGUILayout.LabelField(field.label, new GUIStyle(GUI.skin.label) { fontStyle = FontStyle.Bold });
                var content = new GUIContent(field.name, field.note);
                field.target = EditorGUILayout.ObjectField(content, field.target, field.Type, true);
            }
            if (GUILayout.Button("详细界面"))
                FieldCollectionWindow.Init(self);
            GUILayout.BeginHorizontal();
            if (GUILayout.Button("编辑View脚本"))
                FieldCollectionEntity.OpenScript(FieldCollectionEntity.data.view, self.viewName, self.viewPath);
            if (GUILayout.Button("编辑Model脚本"))
                FieldCollectionEntity.OpenScript(FieldCollectionEntity.data.model, self.modelName, self.modelPath);
            if (GUILayout.Button("编辑Controller脚本"))
                FieldCollectionEntity.OpenScript(FieldCollectionEntity.data.controller, self.controllerName, self.controllerPath);
            GUILayout.EndHorizontal();
            if (GUILayout.Button("生成动态代码"))
                FieldCollectionEntity.CodeGeneration(self, true);
            if (GUILayout.Button("生成固定代码"))
                FieldCollectionEntity.CodeGeneration(self, false);
        }
    }

    public class FieldCollectionEntity
    {
        private static FieldCollection collect;
        private static string fieldName;
        internal static Object selectObject;
        internal static FieldCollectData data = new();
        private static Vector2 scrollPosition;
        private static ReorderableList fieldList;
        internal static bool IsLocked;

        public class FieldCollectData
        {
            public string searchAssemblies = "UnityEngine.CoreModule|Assembly-CSharp|Assembly-CSharp-firstpass";
            public int currMode;
            public FCData view = new()
            {
                inheritTypes = new List<InheritData>()
                {
                    new(false, "None"),
                    new(false, "UnityEngine.MonoBehaviour"),
                    new(true, "Net.Component.SingleCase"),
                    new(true, "GameCore.UIBase"),
                }
            };
            public FCData model = new()
            {
                inheritTypes = new List<InheritData>()
                {
                    new(false, "None"),
                }
            };
            public FCData controller = new()
            {
                inheritTypes = new List<InheritData>()
                {
                    new(false, "None"),
                }
            };
        }

        public class FCData
        {
            public string nameSpace;
            public List<string> filePaths = new();
            public List<InheritData> inheritTypes = new();
            internal string SavePath(int savePathIndex) => (filePaths.Count > 0 ? filePaths[savePathIndex] : string.Empty).Replace("\\", "/"); //苹果mac错误解决
            internal InheritData InheritType(int index) => inheritTypes[index];
            private string[] inheritTypesStr = new string[0];
            internal string[] InheritTypesStr
            {
                get
                {
                    if (inheritTypesStr.Length != inheritTypes.Count)
                    {
                        inheritTypesStr = new string[inheritTypes.Count];
                        for (int i = 0; i < inheritTypesStr.Length; i++)
                            inheritTypesStr[i] = inheritTypes[i].inheritType;
                    }
                    return inheritTypesStr;
                }
            }
            private string[] savePathDisplay = new string[0];
            internal string[] SavePathDisplay
            {
                get
                {
                    if (savePathDisplay.Length != filePaths.Count)
                    {
                        savePathDisplay = new string[filePaths.Count];
                        for (int i = 0; i < filePaths.Count; i++)
                            savePathDisplay[i] = filePaths[i];
                    }
                    return savePathDisplay;
                }
            }
        }

        public class InheritData
        {
            public bool genericType;
            public string inheritType;

            public InheritData() { }

            public InheritData(bool genericType, string inheritType)
            {
                this.genericType = genericType;
                this.inheritType = inheritType;
            }

            public override int GetHashCode()
            {
                return inheritType.GetHashCode();
            }

            public override bool Equals(object obj)
            {
                if (obj is InheritData obj1)
                    return GetHashCode() == obj1.GetHashCode();
                return false;
            }
        }

        internal static void OnEnable(FieldCollection target)
        {
            LoadData();
            collect = target;
            fieldList = new ReorderableList(target.fields, typeof(FieldCollection.Field), true, false, false, false)
            {
                elementHeightCallback = OnElementHeightCallback,
                drawElementCallback = OnDrawElementCallback
            };
            var searchAssemblies = data.searchAssemblies;
            if (!string.IsNullOrEmpty(searchAssemblies))
            {
                var assemblyNames = searchAssemblies.Split('|');
                var types1 = new List<string>();
                var assemblies = AppDomain.CurrentDomain.GetAssemblies();
                foreach (var assemblie in assemblies)
                {
                    var name = assemblie.GetName().Name;
                    if (assemblyNames.Contains(name))
                    {
                        var types = assemblie.GetTypes().Where(t => !t.IsAbstract & !t.IsInterface & !t.IsGenericType & !t.IsGenericTypeDefinition);
                        foreach (var type in types)
                            types1.Add(type.ToString());
                    }
                }
            }
            if (string.IsNullOrEmpty(collect.viewName))
                collect.viewName = collect.name;
        }

        private static float OnElementHeightCallback(int index)
        {
            var field = collect.fields[index];
            float height = 20f;
            if (field.enableLabel)
                height += 20f;
            return height;
        }

        private static void OnDrawElementCallback(Rect rect, int index, bool isActive, bool isFocused)
        {
            if (index >= collect.fields.Count) //移除元素时报错
                return;
            var field = collect.fields[index];
            if (field.enableLabel)
            {
                rect.height = 20f;
                field.label = EditorGUI.TextField(new Rect(rect) { width = rect.width }, field.label, new GUIStyle(GUI.skin.label) { fontStyle = FontStyle.Bold });
                rect.y += 20f;
            }
            EditorGUILayout.BeginHorizontal();
            EditorGUI.BeginChangeCheck();
            field.name = EditorGUI.TextField(new Rect(rect) { width = 150 }, field.name, GUI.skin.label);
            if (field.typeNames == null)
                field.Update();
            field.componentIndex = EditorGUI.Popup(new Rect(rect) { x = 150, width = 200 }, field.componentIndex, field.typeNames);
            field.typeName = field.typeNames[field.componentIndex];
            field.target = EditorGUI.ObjectField(new Rect(rect) { x = 355, width = 150 }, field.target, field.Type, true);
            field.note = EditorGUI.TextField(new Rect(rect) { x = 510, width = rect.width - 540 }, field.note);
            if (string.IsNullOrEmpty(field.note))
            {
                var style = new GUIStyle(GUI.skin.label);
                style.normal.textColor = Color.grey;
                EditorGUI.LabelField(new Rect(rect) { x = 512, width = rect.width - 538 }, "注释!", style);
            }
            if (GUI.Button(new Rect(rect) { x = rect.width - 25, width = 25 }, field.enableLabel ? "-" : "+"))
            {
                field.enableLabel = !field.enableLabel;
                SetDirty(collect);
            }
            if (GUI.Button(new Rect(rect) { x = rect.width, width = 25 }, "x"))
            {
                collect.fields.RemoveAt(index);
                SetDirty(collect);
            }
            if (EditorGUI.EndChangeCheck())
            {
                field.Update();
                SetDirty(collect);
            }
            EditorGUILayout.EndHorizontal();
        }

        internal static void OnDisable()
        {
            SaveData();
        }

        private static void SetDirty(Object target)
        {
            EditorUtility.SetDirty(collect);
        }

        internal static void LoadData()
        {
            data = PersistHelper.Deserialize<FieldCollectData>("fcdata.json");
        }

        internal static void SaveData()
        {
            PersistHelper.Serialize(data, "fcdata.json");
        }

        internal static void AddField(string typeName)
        {
            var name = fieldName;
            if (name == "")
                name = "name" + collect.nameIndex++;
            foreach (var f in collect.fields)
            {
                if (f.name == fieldName)
                {
                    name += collect.nameIndex++;
                    break;
                }
            }
            var field1 = new FieldCollection.Field() { name = name, typeName = typeName };
            collect.fields.Add(field1);
            if (selectObject != null)
                field1.target = selectObject;
            field1.Update();
            SetDirty(collect);
        }

        public static void OnDragGuiWindow()
        {
            EditorGUILayout.BeginHorizontal();
            data.currMode = EditorGUILayout.Popup("添加字段模式", data.currMode, new string[] { "自动添加字段", "选择添加字段", "修改字段" });
            IsLocked = EditorGUILayout.Toggle(IsLocked, "IN LockButton", GUILayout.Width(20));
            EditorGUILayout.EndHorizontal();
            if ((Event.current.type == EventType.DragUpdated | Event.current.type == EventType.DragPerform) & data.currMode != 2)
            {
                DragAndDrop.visualMode = DragAndDropVisualMode.Copy;//拖动时显示辅助图标
                if (Event.current.type == EventType.DragPerform)
                {
                    if (data.currMode == 0)
                    {
                        var componentPriority = new List<Type>()
                        {
                            typeof(Button), typeof(Toggle), typeof(Text), typeof(Slider), typeof(Scrollbar), typeof(Dropdown),
                            typeof(ScrollRect), typeof(InputField), typeof(Image)
                        };
                        foreach (var obj in DragAndDrop.objectReferences)
                        {
                            fieldName = obj.name.Replace(" ", "").Replace("(", "_").Replace(")", "_");
                            if (obj is GameObject go)
                            {
                                var objects = new List<Object>() { obj };
                                objects.AddRange(go.GetComponents<Component>());
                                foreach (var cp in componentPriority)
                                {
                                    var components = objects.Where(item => item.GetType() == cp).ToList();
                                    if (components.Count > 0)
                                    {
                                        selectObject = components[0];
                                        AddField(components[0].GetType().ToString());
                                        goto J;
                                    }
                                }
                                selectObject = objects[objects.Count - 1];
                                AddField(objects[objects.Count - 1].GetType().ToString());
                            }
                            else if (obj is Component component)
                            {
                                selectObject = component;
                                AddField(component.GetType().ToString());
                            }
                        J:;
                        }
                        return;
                    }
                    else if (data.currMode == 1)
                    {
                        var dict = new Dictionary<Type, List<Object[]>>();
                        foreach (var obj in DragAndDrop.objectReferences)
                        {
                            GameObject gameObject;
                            if (obj is Component component)
                                gameObject = component.gameObject;
                            else
                                gameObject = obj as GameObject;
                            var objects = new List<Object>() { gameObject };
                            objects.AddRange(gameObject.GetComponents<Component>());
                            foreach (var obj1 in objects)
                            {
                                var type = obj1.GetType();
                                if (!dict.TryGetValue(type, out var objects1))
                                    dict.Add(type, objects1 = new List<Object[]>());
                                objects1.Add(new Object[] { obj, obj1 });
                            }
                        }
                        var menu = new GenericMenu();
                        foreach (var item in dict)
                        {
                            var typeName = item.Key.ToString();
                            menu.AddItem(new GUIContent(typeName), false, () =>
                            {
                                foreach (var item1 in item.Value)
                                {
                                    fieldName = item1[0].name.Replace(" ", "").Replace("(", "_").Replace(")", "_");
                                    selectObject = item1[1];
                                    AddField(typeName);
                                }
                            });
                        }
                        menu.ShowAsContext();
                        Event.current.Use();
                        return;
                    }
                }
            }
        }

        public static void OnDrawGUI()
        {
            if (collect == null)
                return;
            EditorGUI.BeginChangeCheck();
            data.searchAssemblies = EditorGUILayout.TextField("搜索的程序集", data.searchAssemblies);
            scrollPosition = GUILayout.BeginScrollView(scrollPosition, false, true);
            fieldList.DoLayoutList();
            GUILayout.EndScrollView();
            DrawMVCSetting("View设置", data.view, ref collect.viewName, ref collect.viewType, ref collect.viewPath);
            DrawMVCSetting("Model设置", data.model, ref collect.modelName, ref collect.modelType, ref collect.modelPath);
            DrawMVCSetting("Controller设置", data.controller, ref collect.controllerName, ref collect.controllerType, ref collect.controllerPath);
            GUILayout.BeginHorizontal();
            if (GUILayout.Button("编辑View脚本"))
                OpenScript(data.view, collect.viewName, collect.viewPath);
            if (GUILayout.Button("编辑Model脚本"))
                OpenScript(data.model, collect.modelName, collect.modelPath);
            if (GUILayout.Button("编辑Controller脚本"))
                OpenScript(data.controller, collect.controllerName, collect.controllerPath);
            GUILayout.EndHorizontal();
            if (GUILayout.Button("生成动态代码"))
                CodeGeneration(collect, true);
            if (GUILayout.Button("生成固定代码"))
                CodeGeneration(collect, false);
            if (EditorGUI.EndChangeCheck())
            {
                SetDirty(collect);
                SaveData();
            }
        }

        private static void DrawMVCSetting(string text, FCData data, ref string mvcName, ref int mvcType, ref int mvcPath)
        {
            GUILayout.Button(text, GUI.skin.GetStyle("dragtabdropwindow"));
            GUILayout.BeginVertical("ProgressBarBack");
            GUILayout.BeginHorizontal();
            var icon = Resources.Load<Texture2D>("Gizmos/Namespace.16.16");
            GUILayout.Label(new GUIContent(icon, "命名空间"), GUILayout.Width(20), GUILayout.Height(20));
            data.nameSpace = EditorGUILayout.TextField(data.nameSpace);

            icon = Resources.Load<Texture2D>("Gizmos/ClassPublic.16.16");
            GUILayout.Label(new GUIContent(icon, "类型名称"), GUILayout.Width(20), GUILayout.Height(20));
            mvcName = EditorGUILayout.TextField(mvcName);

            icon = Resources.Load<Texture2D>("Gizmos/ClassShortcut.16.16");
            GUILayout.Label(new GUIContent(icon, "继承类型"), GUILayout.Width(20), GUILayout.Height(20));
            mvcType = EditorGUILayout.Popup(mvcType, data.InheritTypesStr);

            icon = Resources.Load<Texture2D>("Gizmos/Property.16.16");
            if (GUILayout.Button(new GUIContent("设置", icon), GUILayout.Width(60f)))
                InheritTypeWindow.Init(data);
            GUILayout.EndHorizontal();

            var rect = EditorGUILayout.GetControlRect();
            DragAndDropHandler(data, rect);
            mvcPath = EditorGUI.Popup(new Rect(rect.x, rect.y, rect.width - 90, rect.height), "生成路径", mvcPath, data.SavePathDisplay);
            if (GUI.Button(new Rect(rect.x + rect.width - 90, rect.y, 30, rect.height), "x"))
            {
                if (data.filePaths.Count > 0)
                    data.filePaths.RemoveAt(mvcPath);
                SaveData();
            }
            if (GUI.Button(new Rect(rect.x + rect.width - 60, rect.y, 60, rect.height), "选择"))
            {
                var path = EditorUtility.OpenFolderPanel("选择保存路径", "", "");
                if (string.IsNullOrEmpty(path))
                    return;
                path = PathHelper.GetRelativePath(Application.dataPath, path, '/', '\\');
                if (!data.filePaths.Contains(path))
                {
                    data.filePaths.Add(path);
                    mvcPath = data.filePaths.Count - 1;
                }
                SaveData();
            }
            GUILayout.EndVertical();
        }

        private static void DragAndDropHandler(FCData data, in Rect rect)
        {
            if (rect.Contains(Event.current.mousePosition))
            {
                if (Event.current.type == EventType.DragPerform && DragAndDrop.objectReferences.Length > 0)
                {
                    var path = AssetDatabase.GetAssetPath(DragAndDrop.objectReferences[0]);
                    path = path.Replace('/', '\\');
                    if (!data.filePaths.Contains(path))
                    {
                        data.filePaths.Add(path);
                        collect.viewPath = data.filePaths.Count - 1;
                    }
                    SaveData();
                }
            }
        }

        internal static void CodeGeneration(FieldCollection field, bool isDynamic)
        {
            //兼容旧版本
            CheckMVCScript(data.view);
            CodeGenerationFieldPart(data.view, isDynamic);
            CodeGenerationEditPart(data.view);
            GenerationScript(data.model, collect.modelName, collect.modelType, collect.modelPath);
            GenerationScript(data.controller, collect.controllerName, collect.controllerType, collect.controllerPath);
            AssetDatabase.Refresh();
            field.isDynamic = isDynamic;
            field.compiling = true;
        }

        internal static void OpenScript(FCData data, string mvcName, int mvcPath)
        {
            var path = data.SavePath(mvcPath);
            if (string.IsNullOrEmpty(path))
            {
                Debug.Log("文件未生成!");
                return;
            }
            path = $"{path}/{mvcName}.cs";
            if (File.Exists(path))
                InternalEditorUtility.OpenFileAtLineExternal(path, 0, 0);
            else
                Debug.Log("文件未生成!");
        }

        private static void CheckMVCScript(FCData data)
        {
            var path = data.SavePath(collect.viewPath);
            if (string.IsNullOrEmpty(path))
                return;
            var files = Directory.GetFiles(Application.dataPath, $"{collect.viewName}Ex*.cs", SearchOption.AllDirectories);
            if (files.Length == 0)
                return;
            byte[] bytes;
            var filePath = $"{path}/{collect.viewName}.cs";
            if (File.Exists(filePath))
            {
                bytes = File.ReadAllBytes(filePath);
                var designerFile = $"{path}/{collect.viewName}.Designer.cs";
                File.WriteAllBytes(designerFile, bytes);
            }
            bytes = File.ReadAllBytes(files[0]);
            File.WriteAllBytes(filePath, bytes);
            File.Delete(files[0]);
        }

        private static void CodeGenerationEditPart(FCData data)
        {
            var codeTemplate = @"namespace {nameSpace} 
{
--
    //项目需要用到UTF8编码进行保存, 默认情况下是中文编码(GB2312), 如果更新MVC后发现脚本的中文乱码则需要处理一下
    //以下是设置UTF8编码的Url:方法二 安装插件
    //url:https://blog.csdn.net/hfy1237/article/details/129858976
    public partial class {typeName}
    {
        private void Start()
        {
            InitListener();
        }

        public void InitListener()
        {
--
            {AddListener}
--
        }
--
        private void {methodEvent}
        {
        }
--
    }
--
}";
            var hasNs = !string.IsNullOrEmpty(data.nameSpace);
            if (string.IsNullOrEmpty(collect.viewName))
                collect.viewName = collect.name;
            if (!codeTemplate.Contains("\r\n")) //上面代码有时只看到\n 所以需要处理一下
                codeTemplate = codeTemplate.Replace("\n", "\r\n");
            codeTemplate = codeTemplate.Replace("{nameSpace}", data.nameSpace);
            var typeName = collect.viewName;
            codeTemplate = codeTemplate.Replace("{typeName}", typeName);
            var codes = codeTemplate.Split(new string[] { "--\r\n" }, StringSplitOptions.None);
            var codeText = new StringBuilder();
            var lostenerCodeText = new StringBuilder();
            if (hasNs) codeText.Append(codes[0]);
            codeText.Append(codes[1]);
            for (int i = 0; i < collect.fields.Count; i++)
            {
                if (collect.fields[i].Type == typeof(Button) || collect.fields[i].Type.IsSubclassOf(typeof(Button)))
                {
                    var addListenerText = $"{collect.fields[i].name}.onClick.AddListener(On{collect.fields[i].name}Click);";
                    var fieldCode = codes[2].Replace("{AddListener}", addListenerText);
                    codeText.Append(fieldCode);

                    fieldCode = codes[4].Replace("{methodEvent}", $"On{collect.fields[i].name}Click()");
                    lostenerCodeText.Append(fieldCode);
                }
                else if (collect.fields[i].Type == typeof(Toggle) || collect.fields[i].Type.IsSubclassOf(typeof(Toggle)))
                {
                    var addListenerText = $"{collect.fields[i].name}.onValueChanged.AddListener(On{collect.fields[i].name}Changed);";
                    var fieldCode = codes[2].Replace("{AddListener}", addListenerText);
                    codeText.Append(fieldCode);

                    fieldCode = codes[4].Replace("{methodEvent}", $"On{collect.fields[i].name}Changed(bool isOn)");
                    lostenerCodeText.Append(fieldCode);
                }
            }
            codeText.Append(codes[3]);
            codeText.AppendLine();
            codeText.Append(lostenerCodeText.ToString());
            codeText.Append(codes[5]);
            if (hasNs) codeText.Append(codes[6]);
            var scriptCode = codeText.ToString();
            if (!hasNs)
            {
                var scriptCodes = scriptCode.Split(new string[] { "\r\n" }, StringSplitOptions.None);
                codeText.Clear();
                for (int i = 0; i < scriptCodes.Length; i++)
                {
                    if (scriptCodes[i].StartsWith("        "))
                        scriptCodes[i] = scriptCodes[i].Remove(0, 4);
                    else if (scriptCodes[i].StartsWith("    "))
                        scriptCodes[i] = scriptCodes[i].Remove(0, 4);
                    codeText.AppendLine(scriptCodes[i]);
                }
                scriptCode = codeText.ToString();
            }
            while (scriptCode.EndsWith("\n") | scriptCode.EndsWith("\r"))
                scriptCode = scriptCode.Remove(scriptCode.Length - 1, 1);
            var path = data.SavePath(collect.viewPath);
            if (string.IsNullOrEmpty(path))
                return;
            path += $"/{collect.viewName}.cs";
            if (File.Exists(path))
            {
                var lines = new List<string>(File.ReadAllLines(path));
                int startIndex = 0;
                for (int i = 0; i < lines.Count; i++)
                {
                    if (lines[i].Contains("public void InitListener()"))
                    {
                        startIndex = i + 2;
                        break;
                    }
                }
                for (int i = 0; i < collect.fields.Count; i++)
                {
                    var isBtn = collect.fields[i].Type == typeof(Button) || collect.fields[i].Type.IsSubclassOf(typeof(Button));
                    var isToggle = collect.fields[i].Type == typeof(Toggle) || collect.fields[i].Type.IsSubclassOf(typeof(Toggle));
                    if (!isBtn & !isToggle)
                        continue;
                    var addListenerText = $"{collect.fields[i].name}.{(isBtn ? "onClick" : "onValueChanged")}.AddListener"; //监听的方法有时候需要改动,所以只判断一半
                    if (!Contains(lines, addListenerText))
                    {
                        addListenerText += $"(On{collect.fields[i].name}{(isBtn ? "Click" : "Changed")});";
                        lines.Insert(startIndex, (hasNs ? "            " : "        ") + addListenerText);
                        startIndex++;
                        var fieldCode = codes[4].Replace("{methodEvent}", $"On{collect.fields[i].name}{(isBtn ? "Click()" : "Changed(bool isOn)")}");
                        var fieldCodes = fieldCode.Split(new string[] { "\r\n" }, StringSplitOptions.RemoveEmptyEntries);
                        for (int x = 0; x < fieldCodes.Length; x++)
                        {
                            var fieldCode2 = fieldCodes[x];
                            if (!hasNs)
                            {
                                if (fieldCode2.StartsWith("        "))
                                    fieldCode2 = fieldCode2.Remove(0, 4);
                                else if (fieldCode2.StartsWith("    "))
                                    fieldCode2 = fieldCode2.Remove(0, 4);
                            }
                            lines.Insert(lines.Count - (hasNs ? 2 : 1), fieldCode2);
                        }
                    }
                }
                scriptCode = "";
                for (int i = 0; i < lines.Count; i++)
                    scriptCode += lines[i] + "\r\n";
            }
            File.WriteAllText(path, scriptCode);
            Debug.Log($"生成成功:{path}");
        }

        private static void CodeGenerationFieldPart(FCData data, bool isDynamic)
        {
            var codeTemplate = @"namespace {nameSpace} 
{
--
    public partial class {typeName} {inherit}
    {
--
        public MVC.View.FieldCollection collect;
--
        {note}
        {field}
--
        public void Init(MVC.View.FieldCollection collect)
        {
            this.collect = collect;
        }

#if UNITY_EDITOR
        private void OnValidate()
        {
            var getComponentMethod = GetType().GetMethod(""GetComponent"", new System.Type[] { typeof(System.Type) }); //当处于热更新脚本, 不继承MonoBehaviour时处理
            if (getComponentMethod != null)
                collect = getComponentMethod.Invoke(this, new object[] { typeof(MVC.View.FieldCollection) }) as MVC.View.FieldCollection;
        }
#endif
--
    }
--
}";
            var hasNs = !string.IsNullOrEmpty(data.nameSpace);
            if (string.IsNullOrEmpty(collect.viewName))
                collect.viewName = collect.name;
            codeTemplate = codeTemplate.Replace("{nameSpace}", data.nameSpace);
            var typeName = collect.viewName;
            codeTemplate = codeTemplate.Replace("{typeName}", typeName);
            var inheritData = data.InheritType(collect.viewType);
            var inheritType = inheritData.genericType ? $"{inheritData.inheritType}<{typeName}>" : inheritData.inheritType;
            if (!string.IsNullOrEmpty(inheritType) && inheritType != "None")
                codeTemplate = codeTemplate.Replace("{inherit}", $": {inheritType}");
            else
                codeTemplate = codeTemplate.Replace("{inherit}", "");
            var codes = codeTemplate.Split(new string[] { "--\r\n" }, StringSplitOptions.None);
            var codeText = new StringBuilder();
            if (hasNs) codeText.Append(codes[0]);
            codeText.Append(codes[1]);
            if (isDynamic)
                codeText.Append(codes[2]);
            for (int i = 0; i < collect.fields.Count; i++)
            {
                string fieldCode;
                if (isDynamic)
                    fieldCode = codes[3].Replace("{field}", $"public {collect.fields[i].Type} {collect.fields[i].name} {{ get => collect.Get<{collect.fields[i].Type}>({i}); set => collect.Set({i}, value); }}");
                else
                    fieldCode = codes[3].Replace("{field}", $"public {collect.fields[i].Type} {collect.fields[i].name};");
                fieldCode = fieldCode.Replace("{note}", string.IsNullOrEmpty(collect.fields[i].note) ? "" : $"/// <summary>{collect.fields[i].note}</summary>");
                codeText.Append(fieldCode);
            }
            codeText.AppendLine();
            if (isDynamic)
                codeText.Append(codes[4]);
            codeText.Append(codes[5]);
            if (hasNs) codeText.Append(codes[6]);
            var scriptCode = codeText.ToString();
            if (!hasNs)
            {
                var scriptCodes = scriptCode.Split(new string[] { "\r\n" }, StringSplitOptions.None);
                codeText.Clear();
                for (int i = 0; i < scriptCodes.Length; i++)
                {
                    if (scriptCodes[i].StartsWith("        "))
                        scriptCodes[i] = scriptCodes[i].Remove(0, 4);
                    else if (scriptCodes[i].StartsWith("    "))
                        scriptCodes[i] = scriptCodes[i].Remove(0, 4);
                    codeText.AppendLine(scriptCodes[i]);
                }
                scriptCode = codeText.ToString();
            }
            while (scriptCode.EndsWith("\n") | scriptCode.EndsWith("\r"))
                scriptCode = scriptCode.Remove(scriptCode.Length - 1, 1);
            var path = data.SavePath(collect.viewPath);
            if (string.IsNullOrEmpty(path))
                return;
            path += $"/{collect.viewName}.Designer.cs";
            File.WriteAllText(path, scriptCode);
            Debug.Log($"生成成功:{path}");
        }

        private static bool Contains(List<string> list, string text)
        {
            for (int i = 0; i < list.Count; i++)
            {
                if (list[i].Contains(text))
                    return true;
            }
            return false;
        }

        private static void GenerationScript(FCData data, string typeName, int mvcType, int mvcPath)
        {
            if (string.IsNullOrEmpty(typeName))
                return;
            var codeTemplate = @"namespace {nameSpace} 
{
--
    public partial class {typeName} {inherit}
    {
    }
--
}";
            var hasNs = !string.IsNullOrEmpty(data.nameSpace);
            codeTemplate = codeTemplate.Replace("{nameSpace}", data.nameSpace);
            codeTemplate = codeTemplate.Replace("{typeName}", typeName);
            var inheritData = data.InheritType(mvcType);
            var inheritType = inheritData.genericType ? $"{inheritData.inheritType}<{typeName}>" : inheritData.inheritType;
            if (!string.IsNullOrEmpty(inheritType) && inheritType != "None")
                codeTemplate = codeTemplate.Replace("{inherit}", $": {inheritType}");
            else
                codeTemplate = codeTemplate.Replace("{inherit}", "");
            var codes = codeTemplate.Split(new string[] { "--\r\n" }, StringSplitOptions.None);
            var codeText = new StringBuilder();
            if (hasNs) codeText.Append(codes[0]);
            codeText.Append(codes[1]);
            if (hasNs) codeText.Append(codes[2]);
            var scriptCode = codeText.ToString();
            if (!hasNs)
            {
                var scriptCodes = scriptCode.Split(new string[] { "\r\n" }, StringSplitOptions.None);
                codeText.Clear();
                for (int i = 0; i < scriptCodes.Length; i++)
                {
                    if (scriptCodes[i].StartsWith("        "))
                        scriptCodes[i] = scriptCodes[i].Remove(0, 4);
                    else if (scriptCodes[i].StartsWith("    "))
                        scriptCodes[i] = scriptCodes[i].Remove(0, 4);
                    codeText.AppendLine(scriptCodes[i]);
                }
                scriptCode = codeText.ToString();
            }
            while (scriptCode.EndsWith("\n") | scriptCode.EndsWith("\r"))
                scriptCode = scriptCode.Remove(scriptCode.Length - 1, 1);
            var path = data.SavePath(mvcPath);
            if (string.IsNullOrEmpty(path))
                return;
            path = $"{path}/{typeName}.cs";
            if (File.Exists(path))
                return;
            File.WriteAllText(path, scriptCode);
            Debug.Log($"生成成功:{path}");
        }

        [DidReloadScripts]
        static void OnScriptCompilation()
        {
            foreach (var gameObject in Selection.gameObjects)
            {
                if (gameObject == null)
                    continue;
                if (!gameObject.TryGetComponent<FieldCollection>(out var fieldCollection))
                    continue;
                if (fieldCollection.compiling)
                {
                    fieldCollection.compiling = false;
                    var data = PersistHelper.Deserialize<FieldCollectData>("fcdata.json");
                    string componentTypeName;
                    if (string.IsNullOrEmpty(data.view.nameSpace))
                        componentTypeName = fieldCollection.viewName;
                    else
                        componentTypeName = data.view.nameSpace + "." + fieldCollection.viewName;
                    var type = AssemblyHelper.GetType(componentTypeName);
                    if (type == null)
                        continue;
                    if (!type.IsSubclassOf(typeof(Component)))
                        continue;
                    if (!fieldCollection.TryGetComponent(type, out var component))
                        component = fieldCollection.gameObject.AddComponent(type);
                    if (fieldCollection.isDynamic)
                    {
                        var onValidateMethod = type.GetMethod("OnValidate", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                        onValidateMethod.Invoke(component, null);
                    }
                    else
                    {
                        foreach (var item in fieldCollection.fields)
                        {
                            var field = type.GetField(item.name, BindingFlags.Public | BindingFlags.Instance);
                            if (field == null) continue;
                            field.SetValue(component, item.target);
                        }
                        SetDirty(component);
                    }
                }
            }
        }
    }
}
#endif