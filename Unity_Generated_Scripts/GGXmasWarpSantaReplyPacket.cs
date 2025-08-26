// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GGXmasWarpSantaReplyPacket : IMessage<GGXmasWarpSantaReplyPacket>
    {
        private static readonly MessageParser<GGXmasWarpSantaReplyPacket> _parser = new MessageParser<GGXmasWarpSantaReplyPacket>(() => new GGXmasWarpSantaReplyPacket());
        
        public static MessageParser<GGXmasWarpSantaReplyPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GGXmasWarpSantaReplyPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint channel_;
        public uint Channel
        {
            get { return channel_; }
            set { channel_ = value; }
        }

        public GGXmasWarpSantaReplyPacket Clone() { return new GGXmasWarpSantaReplyPacket(this); }

        public GGXmasWarpSantaReplyPacket(GGXmasWarpSantaReplyPacket other) : this()
        {
            channel_ = other.channel_;
        }

        public override bool Equals(object other) { return Equals(other as GGXmasWarpSantaReplyPacket); }
        
        public bool Equals(GGXmasWarpSantaReplyPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GGXmasWarpSantaReplyPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
