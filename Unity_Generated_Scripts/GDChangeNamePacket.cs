// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GDChangeNamePacket : IMessage<GDChangeNamePacket>
    {
        private static readonly MessageParser<GDChangeNamePacket> _parser = new MessageParser<GDChangeNamePacket>(() => new GDChangeNamePacket());
        
        public static MessageParser<GDChangeNamePacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GDChangeNamePacket() { OnConstruction(); }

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

        public GDChangeNamePacket Clone() { return new GDChangeNamePacket(this); }

        public GDChangeNamePacket(GDChangeNamePacket other) : this()
        {
            pid_ = other.pid_;
            name_ = other.name_;
        }

        public override bool Equals(object other) { return Equals(other as GDChangeNamePacket); }
        
        public bool Equals(GDChangeNamePacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GDChangeNamePacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
