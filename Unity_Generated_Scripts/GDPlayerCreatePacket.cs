// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GDPlayerCreatePacket : IMessage<GDPlayerCreatePacket>
    {
        private static readonly MessageParser<GDPlayerCreatePacket> _parser = new MessageParser<GDPlayerCreatePacket>(() => new GDPlayerCreatePacket());
        
        public static MessageParser<GDPlayerCreatePacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GDPlayerCreatePacket() { OnConstruction(); }

        partial void OnConstruction();

        private Google.Protobuf.ByteString login_;
        public Google.Protobuf.ByteString Login
        {
            get { return login_; }
            set { login_ = value; }
        }

        private Google.Protobuf.ByteString passwd_;
        public Google.Protobuf.ByteString Passwd
        {
            get { return passwd_; }
            set { passwd_ = value; }
        }

        private uint account_id_;
        public uint AccountId
        {
            get { return account_id_; }
            set { account_id_ = value; }
        }

        private uint account_index_;
        public uint AccountIndex
        {
            get { return account_index_; }
            set { account_index_ = value; }
        }

        private TPlayerTable player_table_;
        public TPlayerTable PlayerTable
        {
            get { return player_table_; }
            set { player_table_ = value; }
        }

        public GDPlayerCreatePacket Clone() { return new GDPlayerCreatePacket(this); }

        public GDPlayerCreatePacket(GDPlayerCreatePacket other) : this()
        {
            login_ = other.login_;
            passwd_ = other.passwd_;
            account_id_ = other.account_id_;
            account_index_ = other.account_index_;
            player_table_ = other.player_table_;
        }

        public override bool Equals(object other) { return Equals(other as GDPlayerCreatePacket); }
        
        public bool Equals(GDPlayerCreatePacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GDPlayerCreatePacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
