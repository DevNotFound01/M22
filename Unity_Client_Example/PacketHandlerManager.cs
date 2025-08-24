using System;
using System.Collections.Generic;
using Google.Protobuf;
using UnityEngine;

namespace GameClient
{
    /// <summary>
    /// Manages packet handlers for different protobuf message types
    /// </summary>
    public class PacketHandlerManager
    {
        private readonly Dictionary<Type, Delegate> handlers;
        
        public PacketHandlerManager()
        {
            handlers = new Dictionary<Type, Delegate>();
        }
        
        /// <summary>
        /// Registers a handler for a specific packet type
        /// </summary>
        /// <typeparam name="T">The protobuf message type</typeparam>
        /// <param name="handler">The handler function</param>
        public void RegisterHandler<T>(Action<T> handler) where T : IMessage
        {
            var messageType = typeof(T);
            
            if (handlers.ContainsKey(messageType))
            {
                Debug.LogWarning($"Handler for {messageType.Name} already registered. Overwriting.");
            }
            
            handlers[messageType] = handler;
        }
        
        /// <summary>
        /// Unregisters a handler for a specific packet type
        /// </summary>
        /// <typeparam name="T">The protobuf message type</typeparam>
        public void UnregisterHandler<T>() where T : IMessage
        {
            var messageType = typeof(T);
            handlers.Remove(messageType);
        }
        
        /// <summary>
        /// Handles an incoming packet by calling the appropriate registered handler
        /// </summary>
        /// <param name="packet">The protobuf message to handle</param>
        /// <returns>True if a handler was found and called, false otherwise</returns>
        public bool HandlePacket(IMessage packet)
        {
            if (packet == null) return false;
            
            var packetType = packet.GetType();
            
            if (handlers.TryGetValue(packetType, out var handler))
            {
                try
                {
                    // Invoke the handler with the packet
                    handler.DynamicInvoke(packet);
                    return true;
                }
                catch (Exception e)
                {
                    Debug.LogError($"Error handling packet {packetType.Name}: {e.Message}");
                    return false;
                }
            }
            
            Debug.LogWarning($"No handler registered for packet type: {packetType.Name}");
            return false;
        }
        
        /// <summary>
        /// Checks if a handler is registered for a specific packet type
        /// </summary>
        /// <typeparam name="T">The protobuf message type</typeparam>
        /// <returns>True if a handler is registered, false otherwise</returns>
        public bool HasHandler<T>() where T : IMessage
        {
            return handlers.ContainsKey(typeof(T));
        }
        
        /// <summary>
        /// Gets the number of registered handlers
        /// </summary>
        public int HandlerCount => handlers.Count;
        
        /// <summary>
        /// Clears all registered handlers
        /// </summary>
        public void ClearAllHandlers()
        {
            handlers.Clear();
        }
        
        /// <summary>
        /// Gets all registered packet types
        /// </summary>
        /// <returns>Array of registered packet types</returns>
        public Type[] GetRegisteredTypes()
        {
            var types = new Type[handlers.Count];
            handlers.Keys.CopyTo(types, 0);
            return types;
        }
    }
}