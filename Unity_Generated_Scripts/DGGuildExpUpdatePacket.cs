// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class DGGuildExpUpdatePacket : IMessage<DGGuildExpUpdatePacket>
    {
        private static readonly MessageParser<DGGuildExpUpdatePacket> _parser = new MessageParser<DGGuildExpUpdatePacket>(() => new DGGuildExpUpdatePacket());
        
        public static MessageParser<DGGuildExpUpdatePacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public DGGuildExpUpdatePacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint guild_id_;
        public uint GuildId
        {
            get { return guild_id_; }
            set { guild_id_ = value; }
        }

        private int amount_;
        public int Amount
        {
            get { return amount_; }
            set { amount_ = value; }
        }

        public DGGuildExpUpdatePacket Clone() { return new DGGuildExpUpdatePacket(this); }

        public DGGuildExpUpdatePacket(DGGuildExpUpdatePacket other) : this()
        {
            guild_id_ = other.guild_id_;
            amount_ = other.amount_;
        }

        public override bool Equals(object other) { return Equals(other as DGGuildExpUpdatePacket); }
        
        public bool Equals(DGGuildExpUpdatePacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(DGGuildExpUpdatePacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
