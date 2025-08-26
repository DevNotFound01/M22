// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GDGuildExpUpdatePacket : IMessage<GDGuildExpUpdatePacket>
    {
        private static readonly MessageParser<GDGuildExpUpdatePacket> _parser = new MessageParser<GDGuildExpUpdatePacket>(() => new GDGuildExpUpdatePacket());
        
        public static MessageParser<GDGuildExpUpdatePacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GDGuildExpUpdatePacket() { OnConstruction(); }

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

        public GDGuildExpUpdatePacket Clone() { return new GDGuildExpUpdatePacket(this); }

        public GDGuildExpUpdatePacket(GDGuildExpUpdatePacket other) : this()
        {
            guild_id_ = other.guild_id_;
            amount_ = other.amount_;
        }

        public override bool Equals(object other) { return Equals(other as GDGuildExpUpdatePacket); }
        
        public bool Equals(GDGuildExpUpdatePacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GDGuildExpUpdatePacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
