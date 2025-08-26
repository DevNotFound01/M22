// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GDPlayerDeletePacket : IMessage<GDPlayerDeletePacket>
    {
        private static readonly MessageParser<GDPlayerDeletePacket> _parser = new MessageParser<GDPlayerDeletePacket>(() => new GDPlayerDeletePacket());
        
        public static MessageParser<GDPlayerDeletePacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GDPlayerDeletePacket() { OnConstruction(); }

        partial void OnConstruction();

        private Google.Protobuf.ByteString login_;
        public Google.Protobuf.ByteString Login
        {
            get { return login_; }
            set { login_ = value; }
        }

        private uint player_id_;
        public uint PlayerId
        {
            get { return player_id_; }
            set { player_id_ = value; }
        }

        private uint account_index_;
        public uint AccountIndex
        {
            get { return account_index_; }
            set { account_index_ = value; }
        }

        private Google.Protobuf.ByteString private_code_;
        public Google.Protobuf.ByteString PrivateCode
        {
            get { return private_code_; }
            set { private_code_ = value; }
        }

        public GDPlayerDeletePacket Clone() { return new GDPlayerDeletePacket(this); }

        public GDPlayerDeletePacket(GDPlayerDeletePacket other) : this()
        {
            login_ = other.login_;
            player_id_ = other.player_id_;
            account_index_ = other.account_index_;
            private_code_ = other.private_code_;
        }

        public override bool Equals(object other) { return Equals(other as GDPlayerDeletePacket); }
        
        public bool Equals(GDPlayerDeletePacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GDPlayerDeletePacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
