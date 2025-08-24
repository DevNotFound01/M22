// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class DGPlayerCreateSuccessPacket : IMessage<DGPlayerCreateSuccessPacket>
    {
        private static readonly MessageParser<DGPlayerCreateSuccessPacket> _parser = new MessageParser<DGPlayerCreateSuccessPacket>(() => new DGPlayerCreateSuccessPacket());
        
        public static MessageParser<DGPlayerCreateSuccessPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public DGPlayerCreateSuccessPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint account_index_;
        public uint AccountIndex
        {
            get { return account_index_; }
            set { account_index_ = value; }
        }

        private TSimplePlayer player_;
        public TSimplePlayer Player
        {
            get { return player_; }
            set { player_ = value; }
        }

        public DGPlayerCreateSuccessPacket Clone() { return new DGPlayerCreateSuccessPacket(this); }

        public DGPlayerCreateSuccessPacket(DGPlayerCreateSuccessPacket other) : this()
        {
            account_index_ = other.account_index_;
            player_ = other.player_;
        }

        public override bool Equals(object other) { return Equals(other as DGPlayerCreateSuccessPacket); }
        
        public bool Equals(DGPlayerCreateSuccessPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(DGPlayerCreateSuccessPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
