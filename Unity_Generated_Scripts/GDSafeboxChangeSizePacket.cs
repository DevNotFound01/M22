// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GDSafeboxChangeSizePacket : IMessage<GDSafeboxChangeSizePacket>
    {
        private static readonly MessageParser<GDSafeboxChangeSizePacket> _parser = new MessageParser<GDSafeboxChangeSizePacket>(() => new GDSafeboxChangeSizePacket());
        
        public static MessageParser<GDSafeboxChangeSizePacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GDSafeboxChangeSizePacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint account_id_;
        public uint AccountId
        {
            get { return account_id_; }
            set { account_id_ = value; }
        }

        private uint size_;
        public uint Size
        {
            get { return size_; }
            set { size_ = value; }
        }

        public GDSafeboxChangeSizePacket Clone() { return new GDSafeboxChangeSizePacket(this); }

        public GDSafeboxChangeSizePacket(GDSafeboxChangeSizePacket other) : this()
        {
            account_id_ = other.account_id_;
            size_ = other.size_;
        }

        public override bool Equals(object other) { return Equals(other as GDSafeboxChangeSizePacket); }
        
        public bool Equals(GDSafeboxChangeSizePacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GDSafeboxChangeSizePacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
