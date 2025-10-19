#if UNITY_STANDALONE || UNITY_ANDROID || UNITY_IOS || UNITY_WSA || UNITY_WEBGL
namespace MVC.View
{
    using Net.Helper;
    using System;
    using System.Collections.Generic;
    using UnityEngine;
    using Object = UnityEngine.Object;

    public class FieldCollection : MonoBehaviour
    {
        [Serializable]
        public class Field
        {
            public string name;
            public string typeName;
            public Object target;
#if UNITY_EDITOR
            public int componentIndex;
            public string[] typeNames;
            public bool enableLabel;
            public string label;
            public string note;
#endif
            private Type type;
            public Type Type
            {
                get => type ??= AssemblyHelper.GetType(typeName);
                set => type = value;
            }
            public T To<T>() where T : Object
            {
                return target as T;
            }

#if UNITY_EDITOR
            public void Update()
            {
                type = null; //要清空, 后面修改的类型才生效
                if (target == null)
                {
                    typeName = "UnityEngine.Object";
                    typeNames = new string[] { "UnityEngine.Object" };
                    type = typeof(Object);
                    componentIndex = 0;
                    return;
                }
                GameObject gameObject;
                if (target is Component component)
                    gameObject = component.gameObject;
                else
                    gameObject = target as GameObject;
                var components = gameObject.GetComponents<Component>();
                var objects = new List<Object>() { gameObject };
                objects.AddRange(components);
                typeNames = new string[objects.Count];
                for (int a = 0; a < objects.Count; a++)
                    typeNames[a] = objects[a].GetType().ToString();
                if (Type == typeof(GameObject) | Type == typeof(Object))
                {
                    target = gameObject;
                    componentIndex = 0;
                }
                else
                {
                    for (int i = 0; i < components.Length; i++)
                    {
                        if (components[i].GetType() == Type)
                        {
                            target = components[i];
                            componentIndex = i + 1; // +1是前面有gameobject
                            break;
                        }
                    }
                }
            }
#endif
        }
        public List<Field> fields = new();
#if UNITY_EDITOR
        public int nameIndex;
        public bool compiling;
        public bool isDynamic;
        public string viewName;
        public int viewPath;
        public int viewType;
        public string modelName;
        public int modelPath;
        public int modelType;
        public string controllerName;
        public int controllerPath;
        public int controllerType;
#endif
        public Field this[int index]
        {
            get => fields[index];
            set
            {
                fields[index].target = value.target;
                fields[index].typeName = value.typeName;
                fields[index].name = value.name;
            }
        }

        public Field this[string name]
        {
            get => fields.FindLast(x => x.name == name);
            set
            {
                foreach (Field f in fields)
                {
                    if (f.name == name)
                    {
                        f.name = value.name;
                        f.typeName = value.typeName;
                        f.Type = value.Type;
                        f.target = value.target;
                        return;
                    }
                }
            }
        }

        public T Get<T>(string name) where T : Object
        {
            return this[name].target as T;
        }

        public T Get<T>(int index) where T : Object
        {
            return fields[index].target as T;
        }

        public void Set(string name, Object value)
        {
            this[name].target = value;
        }

        public void Set(int index, Object value)
        {
            fields[index].target = value;
        }
    }
}
#endif