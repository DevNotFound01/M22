// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GDValidLogoutPacket : IMessage<GDValidLogoutPacket>
    {
        private static readonly MessageParser<GDValidLogoutPacket> _parser = new MessageParser<GDValidLogoutPacket>(() => new GDValidLogoutPacket());
        
        public static MessageParser<GDValidLogoutPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GDValidLogoutPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint account_id_;
        public uint AccountId
        {
            get { return account_id_; }
            set { account_id_ = value; }
        }

        public GDValidLogoutPacket Clone() { return new GDValidLogoutPacket(this); }

        public GDValidLogoutPacket(GDValidLogoutPacket other) : this()
        {
            account_id_ = other.account_id_;
        }

        public override bool Equals(object other) { return Equals(other as GDValidLogoutPacket); }
        
        public bool Equals(GDValidLogoutPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GDValidLogoutPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
