// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GDItemDestroyPacket : IMessage<GDItemDestroyPacket>
    {
        private static readonly MessageParser<GDItemDestroyPacket> _parser = new MessageParser<GDItemDestroyPacket>(() => new GDItemDestroyPacket());
        
        public static MessageParser<GDItemDestroyPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GDItemDestroyPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint item_id_;
        public uint ItemId
        {
            get { return item_id_; }
            set { item_id_ = value; }
        }

        private uint pid_;
        public uint Pid
        {
            get { return pid_; }
            set { pid_ = value; }
        }

        public GDItemDestroyPacket Clone() { return new GDItemDestroyPacket(this); }

        public GDItemDestroyPacket(GDItemDestroyPacket other) : this()
        {
            item_id_ = other.item_id_;
            pid_ = other.pid_;
        }

        public override bool Equals(object other) { return Equals(other as GDItemDestroyPacket); }
        
        public bool Equals(GDItemDestroyPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GDItemDestroyPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
