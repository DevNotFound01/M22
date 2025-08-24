// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCChannelPacket : IMessage<GCChannelPacket>
    {
        private static readonly MessageParser<GCChannelPacket> _parser = new MessageParser<GCChannelPacket>(() => new GCChannelPacket());
        
        public static MessageParser<GCChannelPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCChannelPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint channel_;
        public uint Channel
        {
            get { return channel_; }
            set { channel_ = value; }
        }

        public GCChannelPacket Clone() { return new GCChannelPacket(this); }

        public GCChannelPacket(GCChannelPacket other) : this()
        {
            channel_ = other.channel_;
        }

        public override bool Equals(object other) { return Equals(other as GCChannelPacket); }
        
        public bool Equals(GCChannelPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCChannelPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
