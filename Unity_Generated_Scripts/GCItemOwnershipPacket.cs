// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCItemOwnershipPacket : IMessage<GCItemOwnershipPacket>
    {
        private static readonly MessageParser<GCItemOwnershipPacket> _parser = new MessageParser<GCItemOwnershipPacket>(() => new GCItemOwnershipPacket());
        
        public static MessageParser<GCItemOwnershipPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCItemOwnershipPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint vid_;
        public uint Vid
        {
            get { return vid_; }
            set { vid_ = value; }
        }

        private Google.Protobuf.ByteString name_;
        public Google.Protobuf.ByteString Name
        {
            get { return name_; }
            set { name_ = value; }
        }

        public GCItemOwnershipPacket Clone() { return new GCItemOwnershipPacket(this); }

        public GCItemOwnershipPacket(GCItemOwnershipPacket other) : this()
        {
            vid_ = other.vid_;
            name_ = other.name_;
        }

        public override bool Equals(object other) { return Equals(other as GCItemOwnershipPacket); }
        
        public bool Equals(GCItemOwnershipPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCItemOwnershipPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
