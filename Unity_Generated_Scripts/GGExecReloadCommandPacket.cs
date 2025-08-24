// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GGExecReloadCommandPacket : IMessage<GGExecReloadCommandPacket>
    {
        private static readonly MessageParser<GGExecReloadCommandPacket> _parser = new MessageParser<GGExecReloadCommandPacket>(() => new GGExecReloadCommandPacket());
        
        public static MessageParser<GGExecReloadCommandPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GGExecReloadCommandPacket() { OnConstruction(); }

        partial void OnConstruction();

        private Google.Protobuf.ByteString argument_;
        public Google.Protobuf.ByteString Argument
        {
            get { return argument_; }
            set { argument_ = value; }
        }

        public GGExecReloadCommandPacket Clone() { return new GGExecReloadCommandPacket(this); }

        public GGExecReloadCommandPacket(GGExecReloadCommandPacket other) : this()
        {
            argument_ = other.argument_;
        }

        public override bool Equals(object other) { return Equals(other as GGExecReloadCommandPacket); }
        
        public bool Equals(GGExecReloadCommandPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GGExecReloadCommandPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
