using System;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace HotelJuragan.EditorTools
{
    /// <summary>
    /// Workaround for Scene Fusion 2.0.5. Sessions failed within seconds ("The socket is not connected",
    /// "Cannot write over unreleased segment") when the session server refused UDP, although TCP worked.
    /// This turns off Scene Fusion's UDP client frames for every connection, before the first one is sent.
    ///
    /// It uses reflection, so the project still compiles, and this does nothing, without Scene Fusion.
    /// Everyone in a session needs this file. Delete this folder once Scene Fusion fixes the problem.
    /// </summary>
    [InitializeOnLoad]
    internal static class SceneFusionUdpWorkaround
    {
        private const string EditorAssembly = "KinematicSoup.SceneFusion.Editor";
        private const string SceneFusionType = "KS.SceneFusion.Client.Unity.Editor.SceneFusion";
        private const string LogPrefix = "[SceneFusionUdpWorkaround] ";

        private const BindingFlags Declared = BindingFlags.Instance | BindingFlags.Static |
            BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;

        private static readonly MethodInfo s_getSceneFusion;
        private static readonly PropertyInfo s_serviceProperty;
        private static FieldInfo s_roomField;
        private static FieldInfo s_udpField;
        private static object s_lastRoom;

        static SceneFusionUdpWorkaround()
        {
            Type type = Type.GetType(SceneFusionType + ", " + EditorAssembly, false);
            if (type == null)
            {
                return; // Scene Fusion is not installed.
            }

            s_getSceneFusion = FindInHierarchy(type, t => t.GetMethod("Get", Declared, null, Type.EmptyTypes, null));
            s_serviceProperty = FindInHierarchy(type, t => t.GetProperty("Service", Declared));
            if (s_getSceneFusion == null || s_serviceProperty == null)
            {
                WarnIncompatible();
                return;
            }

            // Run before Scene Fusion's own update, so UDP is off before it can send anything.
            EditorApplication.update = (EditorApplication.CallbackFunction)Delegate.Combine(
                new EditorApplication.CallbackFunction(Update), EditorApplication.update);
        }

        private static void Update()
        {
            try
            {
                object sceneFusion = s_getSceneFusion.Invoke(null, null);
                object service = sceneFusion == null ? null : s_serviceProperty.GetValue(sceneFusion);
                if (service == null)
                {
                    return;
                }

                if (s_roomField == null)
                {
                    s_roomField = FindInHierarchy(service.GetType(), t => t.GetField("m_room", Declared));
                    if (s_roomField == null)
                    {
                        Stop();
                        return;
                    }
                }

                object room = s_roomField.GetValue(service);
                if (ReferenceEquals(room, s_lastRoom))
                {
                    return;
                }

                s_lastRoom = room;
                if (room == null)
                {
                    return;
                }

                if (s_udpField == null)
                {
                    s_udpField = FindInHierarchy(room.GetType(), t => t.GetField("m_enableUDPClientFrames", Declared));
                    if (s_udpField == null)
                    {
                        Stop();
                        return;
                    }
                }

                // The public property refuses changes once the connection has started, so set the field.
                s_udpField.SetValue(room, false);
                Debug.Log(LogPrefix + "UDP client frames turned off for this Scene Fusion connection.");
            }
            catch (Exception e)
            {
                Debug.LogException(e);
                Stop();
            }
        }

        private static void Stop()
        {
            EditorApplication.update -= Update;
            WarnIncompatible();
        }

        private static void WarnIncompatible()
        {
            Debug.LogWarning(LogPrefix + "Could not turn UDP off, probably because this Scene Fusion version is " +
                "different. Sessions may fail; check whether this workaround is still needed.");
        }

        private static T FindInHierarchy<T>(Type type, Func<Type, T> find) where T : class
        {
            for (Type t = type; t != null; t = t.BaseType)
            {
                T member = find(t);
                if (member != null)
                {
                    return member;
                }
            }
            return null;
        }
    }
}
