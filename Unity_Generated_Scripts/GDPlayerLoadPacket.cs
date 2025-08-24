// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GDPlayerLoadPacket : IMessage<GDPlayerLoadPacket>
    {
        private static readonly MessageParser<GDPlayerLoadPacket> _parser = new MessageParser<GDPlayerLoadPacket>(() => new GDPlayerLoadPacket());
        
        public static MessageParser<GDPlayerLoadPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GDPlayerLoadPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint account_id_;
        public uint AccountId
        {
            get { return account_id_; }
            set { account_id_ = value; }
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

        public GDPlayerLoadPacket Clone() { return new GDPlayerLoadPacket(this); }

        public GDPlayerLoadPacket(GDPlayerLoadPacket other) : this()
        {
            account_id_ = other.account_id_;
            player_id_ = other.player_id_;
            account_index_ = other.account_index_;
        }

        public override bool Equals(object other) { return Equals(other as GDPlayerLoadPacket); }
        
        public bool Equals(GDPlayerLoadPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GDPlayerLoadPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
