// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GDGuildWarPacket : IMessage<GDGuildWarPacket>
    {
        private static readonly MessageParser<GDGuildWarPacket> _parser = new MessageParser<GDGuildWarPacket>(() => new GDGuildWarPacket());
        
        public static MessageParser<GDGuildWarPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GDGuildWarPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint type_;
        public uint Type
        {
            get { return type_; }
            set { type_ = value; }
        }

        private uint war_;
        public uint War
        {
            get { return war_; }
            set { war_ = value; }
        }

        private uint guild_from_;
        public uint GuildFrom
        {
            get { return guild_from_; }
            set { guild_from_ = value; }
        }

        private uint guild_to_;
        public uint GuildTo
        {
            get { return guild_to_; }
            set { guild_to_ = value; }
        }

        private int war_price_;
        public int WarPrice
        {
            get { return war_price_; }
            set { war_price_ = value; }
        }

        private int initial_score_;
        public int InitialScore
        {
            get { return initial_score_; }
            set { initial_score_ = value; }
        }

        public GDGuildWarPacket Clone() { return new GDGuildWarPacket(this); }

        public GDGuildWarPacket(GDGuildWarPacket other) : this()
        {
            type_ = other.type_;
            war_ = other.war_;
            guild_from_ = other.guild_from_;
            guild_to_ = other.guild_to_;
            war_price_ = other.war_price_;
            initial_score_ = other.initial_score_;
        }

        public override bool Equals(object other) { return Equals(other as GDGuildWarPacket); }
        
        public bool Equals(GDGuildWarPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GDGuildWarPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
