using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Net.Common;
using Net.System;
#if RECAST_NATIVE
using Net.AI.Native;
using static Net.AI.Native.RecastDll;
#else
using Recast;
using static Recast.RecastGlobal;
#endif

namespace Net.AI
{
    [Serializable]
    public unsafe class NavmeshSystem
    {
#if RECAST_NATIVE
        private IntPtr sample;
#else
        private Sample_SoloMesh sample;
#endif
        public BuildSettings buildSettings = BuildSettings.Default;
        private float* m_Paths; // = new float[2048 * 3];
        private float* m_spos;
        private float* m_epos;
#if RECAST_NATIVE
        public IntPtr Sample => sample;
#else
        public Sample_SoloMesh Sample => sample;
#endif
        public FastList<AgentEntity> Agents = new();

        public void Init()
        {
            if (sample == default)
            {
                m_Paths = (float*)Marshal.AllocHGlobal(sizeof(float) * (2048 * 3));
                m_spos = (float*)Marshal.AllocHGlobal(sizeof(float) * 3);
                m_epos = (float*)Marshal.AllocHGlobal(sizeof(float) * 3);
                sample = CreateSoloMesh();
            }
            SetBuildSettings(sample, buildSettings);
        }

        public void Init(string navmeshPath)
        {
            Init();
            if (!LoadNavMesh(sample, navmeshPath))
                throw new Exception($"加载寻路网格数据失败! path:{navmeshPath}");
        }

        public void Init(byte[] navmeshData)
        {
            Init();
            if (navmeshData == null)
                return;
            if (!LoadNavMesh(sample, navmeshData))
                throw new Exception($"加载寻路网格数据失败!");
        }

        public bool LoadNavmesh(byte[] navmeshData) //支持web写法
        {
            return LoadNavMesh(sample, navmeshData);
        }

        public List<Vector3> GetPath(Vector3 currPosition, Vector3 destination, FindPathMode pathMode = FindPathMode.FindPathStraight, dtStraightPathOptions m_straightPathOptions = dtStraightPathOptions.DT_STRAIGHTPATH_ALL_CROSSINGS)
        {
            var paths = new List<Vector3>();
            GetPath(currPosition, destination, paths, pathMode, m_straightPathOptions);
            return paths;
        }

        public unsafe void GetPath(Vector3 currPosition, Vector3 destination, List<Vector3> paths, FindPathMode pathMode = FindPathMode.FindPathStraight, dtStraightPathOptions m_straightPathOptions = dtStraightPathOptions.DT_STRAIGHTPATH_ALL_CROSSINGS)
        {
            m_spos[0] = currPosition.x;
            m_spos[1] = currPosition.y;
            m_spos[2] = currPosition.z;

            m_epos[0] = destination.x;
            m_epos[1] = destination.y;
            m_epos[2] = destination.z;

            paths.Clear();
            int outPointCount;
            if (pathMode == FindPathMode.FindPathStraight)
            {
                FindPathStraight(sample, m_spos, m_epos, m_Paths, out outPointCount, m_straightPathOptions);
            }
            else
            {
                FindPathFollow(sample, m_spos, m_epos, m_Paths, out outPointCount, m_straightPathOptions);
            }
            for (int i = 2; i < outPointCount; i++) //脚下的线不要
            {
                int v = i * 3;
                paths.Add(new Vector3(m_Paths[v - 3], m_Paths[v - 2], m_Paths[v - 1])); //a线
                paths.Add(new Vector3(m_Paths[v + 0], m_Paths[v + 1], m_Paths[v + 2])); //b线
            }
        }

        public void Free()
        {
            if (sample != default)
            {
                FreeSoloMesh(sample);
                if (m_Paths != null)
                {
                    Marshal.FreeHGlobal((IntPtr)m_Paths);
                    m_Paths = null;
                }
                if (m_spos != null)
                {
                    Marshal.FreeHGlobal((IntPtr)m_spos);
                    m_spos = null;
                }
                if (m_epos != null)
                {
                    Marshal.FreeHGlobal((IntPtr)m_epos);
                    m_epos = null;
                }
                sample = default;
            }
        }

        public void SetSettings(BuildSettings buildSettings)
        {
            SetBuildSettings(sample, buildSettings);
        }

        public void Update()
        {
            for (int i = 0; i < Agents.Count; i++)
            {
                Agents[i].OnUpdate(1f / 30f);
            }
        }

        public AgentEntity CreateAgent()
        {
            var agent = new AgentEntity(this);
            Agents.Add(agent);
            return agent;
        }

        public AgentEntity CreateAgent(EntityTransform transform)
        {
            var agent = new AgentEntity(this, transform);
            Agents.Add(agent);
            return agent;
        }
    }
}