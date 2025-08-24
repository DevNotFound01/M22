// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class TAccountTable : IMessage<TAccountTable>
    {
        private static readonly MessageParser<TAccountTable> _parser = new MessageParser<TAccountTable>(() => new TAccountTable());
        
        public static MessageParser<TAccountTable> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public TAccountTable() { OnConstruction(); }

        partial void OnConstruction();

        private uint id_;
        public uint Id
        {
            get { return id_; }
            set { id_ = value; }
        }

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

        private Google.Protobuf.ByteString hwid_;
        public Google.Protobuf.ByteString Hwid
        {
            get { return hwid_; }
            set { hwid_ = value; }
        }

        private Google.Protobuf.ByteString social_id_;
        public Google.Protobuf.ByteString SocialId
        {
            get { return social_id_; }
            set { social_id_ = value; }
        }

        private Google.Protobuf.ByteString status_;
        public Google.Protobuf.ByteString Status
        {
            get { return status_; }
            set { status_ = value; }
        }

        private uint empire_;
        public uint Empire
        {
            get { return empire_; }
            set { empire_ = value; }
        }

        private readonly Google.Protobuf.Collections.RepeatedField<TSimplePlayer> players_ = new Google.Protobuf.Collections.RepeatedField<TSimplePlayer>();
        public Google.Protobuf.Collections.RepeatedField<TSimplePlayer> Players { get { return players_; } }

        private uint tradeblock_;
        public uint Tradeblock
        {
            get { return tradeblock_; }
            set { tradeblock_ = value; }
        }

        private uint hwid2ban_;
        public uint Hwid2ban
        {
            get { return hwid2ban_; }
            set { hwid2ban_ = value; }
        }

        private Google.Protobuf.ByteString hwid2_;
        public Google.Protobuf.ByteString Hwid2
        {
            get { return hwid2_; }
            set { hwid2_ = value; }
        }

        private bool coins_;
        public bool Coins
        {
            get { return coins_; }
            set { coins_ = value; }
        }

        private uint language_;
        public uint Language
        {
            get { return language_; }
            set { language_ = value; }
        }

        private bool temp_login_;
        public bool TempLogin
        {
            get { return temp_login_; }
            set { temp_login_ = value; }
        }

        public TAccountTable Clone() { return new TAccountTable(this); }

        public TAccountTable(TAccountTable other) : this()
        {
            id_ = other.id_;
            login_ = other.login_;
            passwd_ = other.passwd_;
            hwid_ = other.hwid_;
            social_id_ = other.social_id_;
            status_ = other.status_;
            empire_ = other.empire_;
            players_.Add(other.players_);
            tradeblock_ = other.tradeblock_;
            hwid2ban_ = other.hwid2ban_;
            hwid2_ = other.hwid2_;
            coins_ = other.coins_;
            language_ = other.language_;
            temp_login_ = other.temp_login_;
        }

        public override bool Equals(object other) { return Equals(other as TAccountTable); }
        
        public bool Equals(TAccountTable other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(TAccountTable other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
