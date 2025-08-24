// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GDAuthLoginPacket : IMessage<GDAuthLoginPacket>
    {
        private static readonly MessageParser<GDAuthLoginPacket> _parser = new MessageParser<GDAuthLoginPacket>(() => new GDAuthLoginPacket());
        
        public static MessageParser<GDAuthLoginPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GDAuthLoginPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint account_id_;
        public uint AccountId
        {
            get { return account_id_; }
            set { account_id_ = value; }
        }

        private uint login_key_;
        public uint LoginKey
        {
            get { return login_key_; }
            set { login_key_ = value; }
        }

        private Google.Protobuf.ByteString login_;
        public Google.Protobuf.ByteString Login
        {
            get { return login_; }
            set { login_ = value; }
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

        private readonly Google.Protobuf.Collections.RepeatedField<uint> client_keys_ = new Google.Protobuf.Collections.RepeatedField<uint>();
        public Google.Protobuf.Collections.RepeatedField<uint> ClientKeys { get { return client_keys_; } }

        private uint bill_type_;
        public uint BillType
        {
            get { return bill_type_; }
            set { bill_type_ = value; }
        }

        private uint bill_id_;
        public uint BillId
        {
            get { return bill_id_; }
            set { bill_id_ = value; }
        }

        private readonly Google.Protobuf.Collections.RepeatedField<int> premium_times_ = new Google.Protobuf.Collections.RepeatedField<int>();
        public Google.Protobuf.Collections.RepeatedField<int> PremiumTimes { get { return premium_times_; } }

        private uint language_;
        public uint Language
        {
            get { return language_; }
            set { language_ = value; }
        }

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

        private bool temp_login_;
        public bool TempLogin
        {
            get { return temp_login_; }
            set { temp_login_ = value; }
        }

        public GDAuthLoginPacket Clone() { return new GDAuthLoginPacket(this); }

        public GDAuthLoginPacket(GDAuthLoginPacket other) : this()
        {
            account_id_ = other.account_id_;
            login_key_ = other.login_key_;
            login_ = other.login_;
            hwid_ = other.hwid_;
            social_id_ = other.social_id_;
            client_keys_.Add(other.client_keys_);
            bill_type_ = other.bill_type_;
            bill_id_ = other.bill_id_;
            premium_times_.Add(other.premium_times_);
            language_ = other.language_;
            tradeblock_ = other.tradeblock_;
            hwid2ban_ = other.hwid2ban_;
            hwid2_ = other.hwid2_;
            coins_ = other.coins_;
            temp_login_ = other.temp_login_;
        }

        public override bool Equals(object other) { return Equals(other as GDAuthLoginPacket); }
        
        public bool Equals(GDAuthLoginPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GDAuthLoginPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
