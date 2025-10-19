using Net.Event;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace GameCore
{
    public class TimerManager : MonoBehaviour
    {
        public TimerEvent Event = new();
        private readonly Dictionary<string, float> timerDict = new();

        /// <summary>
        /// 检查时间是否到达, 如果时间到达,则重新计算下一次的时间并返回true
        /// </summary>
        /// <param name="name"></param>
        /// <param name="time"></param>
        /// <param name="firstValue">如果此时间名是第一次调用, 需要返回的是true或者false</param>
        /// <returns></returns>
        public bool IsTimeOut(string name, float time, bool firstValue = false)
        {
            if (!timerDict.TryGetValue(name, out var tick))
            {
                timerDict.Add(name, Time.time + time);
                return firstValue;
            }
            if (Time.time >= tick)
            {
                timerDict[name] = Time.time + time;
                return true;
            }
            return false;
        }

        public void RemoveTime(string name)
        {
            timerDict.Remove(name);
        }

        public void Update()
        {
            Event.FixedUpdate();
        }

        public void AddResetEvent(string key, float time, Action action)
        {
            Event.AddResetEvent(key, time, action, 1);
        }
    }
}