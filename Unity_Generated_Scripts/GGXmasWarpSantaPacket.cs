// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GGXmasWarpSantaPacket : IMessage<GGXmasWarpSantaPacket>
    {
        private static readonly MessageParser<GGXmasWarpSantaPacket> _parser = new MessageParser<GGXmasWarpSantaPacket>(() => new GGXmasWarpSantaPacket());
        
        public static MessageParser<GGXmasWarpSantaPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GGXmasWarpSantaPacket() { OnConstruction(); }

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

        public GGXmasWarpSantaPacket Clone() { return new GGXmasWarpSantaPacket(this); }

        public GGXmasWarpSantaPacket(GGXmasWarpSantaPacket other) : this()
        {
            channel_ = other.channel_;
            map_index_ = other.map_index_;
        }

        public override bool Equals(object other) { return Equals(other as GGXmasWarpSantaPacket); }
        
        public bool Equals(GGXmasWarpSantaPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GGXmasWarpSantaPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
