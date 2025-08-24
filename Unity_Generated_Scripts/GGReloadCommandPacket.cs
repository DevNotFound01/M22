// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GGReloadCommandPacket : IMessage<GGReloadCommandPacket>
    {
        private static readonly MessageParser<GGReloadCommandPacket> _parser = new MessageParser<GGReloadCommandPacket>(() => new GGReloadCommandPacket());
        
        public static MessageParser<GGReloadCommandPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GGReloadCommandPacket() { OnConstruction(); }

        partial void OnConstruction();

        private Google.Protobuf.ByteString argument_;
        public Google.Protobuf.ByteString Argument
        {
            get { return argument_; }
            set { argument_ = value; }
        }

        public GGReloadCommandPacket Clone() { return new GGReloadCommandPacket(this); }

        public GGReloadCommandPacket(GGReloadCommandPacket other) : this()
        {
            argument_ = other.argument_;
        }

        public override bool Equals(object other) { return Equals(other as GGReloadCommandPacket); }
        
        public bool Equals(GGReloadCommandPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GGReloadCommandPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
