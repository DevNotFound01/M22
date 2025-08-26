// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class DGChangeNamePacket : IMessage<DGChangeNamePacket>
    {
        private static readonly MessageParser<DGChangeNamePacket> _parser = new MessageParser<DGChangeNamePacket>(() => new DGChangeNamePacket());
        
        public static MessageParser<DGChangeNamePacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public DGChangeNamePacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint pid_;
        public uint Pid
        {
            get { return pid_; }
            set { pid_ = value; }
        }

        private Google.Protobuf.ByteString name_;
        public Google.Protobuf.ByteString Name
        {
            get { return name_; }
            set { name_ = value; }
        }

        public DGChangeNamePacket Clone() { return new DGChangeNamePacket(this); }

        public DGChangeNamePacket(DGChangeNamePacket other) : this()
        {
            pid_ = other.pid_;
            name_ = other.name_;
        }

        public override bool Equals(object other) { return Equals(other as DGChangeNamePacket); }
        
        public bool Equals(DGChangeNamePacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(DGChangeNamePacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
