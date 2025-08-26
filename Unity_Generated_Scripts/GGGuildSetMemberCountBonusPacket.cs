// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GGGuildSetMemberCountBonusPacket : IMessage<GGGuildSetMemberCountBonusPacket>
    {
        private static readonly MessageParser<GGGuildSetMemberCountBonusPacket> _parser = new MessageParser<GGGuildSetMemberCountBonusPacket>(() => new GGGuildSetMemberCountBonusPacket());
        
        public static MessageParser<GGGuildSetMemberCountBonusPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GGGuildSetMemberCountBonusPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint guild_id_;
        public uint GuildId
        {
            get { return guild_id_; }
            set { guild_id_ = value; }
        }

        private int bonus_;
        public int Bonus
        {
            get { return bonus_; }
            set { bonus_ = value; }
        }

        public GGGuildSetMemberCountBonusPacket Clone() { return new GGGuildSetMemberCountBonusPacket(this); }

        public GGGuildSetMemberCountBonusPacket(GGGuildSetMemberCountBonusPacket other) : this()
        {
            guild_id_ = other.guild_id_;
            bonus_ = other.bonus_;
        }

        public override bool Equals(object other) { return Equals(other as GGGuildSetMemberCountBonusPacket); }
        
        public bool Equals(GGGuildSetMemberCountBonusPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GGGuildSetMemberCountBonusPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
