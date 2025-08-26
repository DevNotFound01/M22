// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GDGuildSafeboxAddPacket : IMessage<GDGuildSafeboxAddPacket>
    {
        private static readonly MessageParser<GDGuildSafeboxAddPacket> _parser = new MessageParser<GDGuildSafeboxAddPacket>(() => new GDGuildSafeboxAddPacket());
        
        public static MessageParser<GDGuildSafeboxAddPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GDGuildSafeboxAddPacket() { OnConstruction(); }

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

        private TItemData item_;
        public TItemData Item
        {
            get { return item_; }
            set { item_ = value; }
        }

        public GDGuildSafeboxAddPacket Clone() { return new GDGuildSafeboxAddPacket(this); }

        public GDGuildSafeboxAddPacket(GDGuildSafeboxAddPacket other) : this()
        {
            pid_ = other.pid_;
            name_ = other.name_;
            item_ = other.item_;
        }

        public override bool Equals(object other) { return Equals(other as GDGuildSafeboxAddPacket); }
        
        public bool Equals(GDGuildSafeboxAddPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GDGuildSafeboxAddPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
