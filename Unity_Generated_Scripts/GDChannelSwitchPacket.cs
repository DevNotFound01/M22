// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GDChannelSwitchPacket : IMessage<GDChannelSwitchPacket>
    {
        private static readonly MessageParser<GDChannelSwitchPacket> _parser = new MessageParser<GDChannelSwitchPacket>(() => new GDChannelSwitchPacket());
        
        public static MessageParser<GDChannelSwitchPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GDChannelSwitchPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint channel_;
        public uint Channel
        {
            get { return channel_; }
            set { channel_ = value; }
        }

        private uint map_index_;
        public uint MapIndex
        {
            get { return map_index_; }
            set { map_index_ = value; }
        }

        public GDChannelSwitchPacket Clone() { return new GDChannelSwitchPacket(this); }

        public GDChannelSwitchPacket(GDChannelSwitchPacket other) : this()
        {
            channel_ = other.channel_;
            map_index_ = other.map_index_;
        }

        public override bool Equals(object other) { return Equals(other as GDChannelSwitchPacket); }
        
        public bool Equals(GDChannelSwitchPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GDChannelSwitchPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
