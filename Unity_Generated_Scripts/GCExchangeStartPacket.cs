// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCExchangeStartPacket : IMessage<GCExchangeStartPacket>
    {
        private static readonly MessageParser<GCExchangeStartPacket> _parser = new MessageParser<GCExchangeStartPacket>(() => new GCExchangeStartPacket());
        
        public static MessageParser<GCExchangeStartPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCExchangeStartPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint target_vid_;
        public uint TargetVid
        {
            get { return target_vid_; }
            set { target_vid_ = value; }
        }

        public GCExchangeStartPacket Clone() { return new GCExchangeStartPacket(this); }

        public GCExchangeStartPacket(GCExchangeStartPacket other) : this()
        {
            target_vid_ = other.target_vid_;
        }

        public override bool Equals(object other) { return Equals(other as GCExchangeStartPacket); }
        
        public bool Equals(GCExchangeStartPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCExchangeStartPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
