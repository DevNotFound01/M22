// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCPlayerCreateSuccessPacket : IMessage<GCPlayerCreateSuccessPacket>
    {
        private static readonly MessageParser<GCPlayerCreateSuccessPacket> _parser = new MessageParser<GCPlayerCreateSuccessPacket>(() => new GCPlayerCreateSuccessPacket());
        
        public static MessageParser<GCPlayerCreateSuccessPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCPlayerCreateSuccessPacket() { OnConstruction(); }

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

        public GCPlayerCreateSuccessPacket Clone() { return new GCPlayerCreateSuccessPacket(this); }

        public GCPlayerCreateSuccessPacket(GCPlayerCreateSuccessPacket other) : this()
        {
            account_index_ = other.account_index_;
            player_ = other.player_;
        }

        public override bool Equals(object other) { return Equals(other as GCPlayerCreateSuccessPacket); }
        
        public bool Equals(GCPlayerCreateSuccessPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCPlayerCreateSuccessPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
