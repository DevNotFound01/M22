// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCTargetCreatePacket : IMessage<GCTargetCreatePacket>
    {
        private static readonly MessageParser<GCTargetCreatePacket> _parser = new MessageParser<GCTargetCreatePacket>(() => new GCTargetCreatePacket());
        
        public static MessageParser<GCTargetCreatePacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCTargetCreatePacket() { OnConstruction(); }

        partial void OnConstruction();

        private int id_;
        public int Id
        {
            get { return id_; }
            set { id_ = value; }
        }

        private Google.Protobuf.ByteString name_;
        public Google.Protobuf.ByteString Name
        {
            get { return name_; }
            set { name_ = value; }
        }

        private uint vid_;
        public uint Vid
        {
            get { return vid_; }
            set { vid_ = value; }
        }

        private uint type_;
        public uint Type
        {
            get { return type_; }
            set { type_ = value; }
        }

        public GCTargetCreatePacket Clone() { return new GCTargetCreatePacket(this); }

        public GCTargetCreatePacket(GCTargetCreatePacket other) : this()
        {
            id_ = other.id_;
            name_ = other.name_;
            vid_ = other.vid_;
            type_ = other.type_;
        }

        public override bool Equals(object other) { return Equals(other as GCTargetCreatePacket); }
        
        public bool Equals(GCTargetCreatePacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCTargetCreatePacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
