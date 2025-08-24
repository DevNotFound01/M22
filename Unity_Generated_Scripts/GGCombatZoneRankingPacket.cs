// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GGCombatZoneRankingPacket : IMessage<GGCombatZoneRankingPacket>
    {
        private static readonly MessageParser<GGCombatZoneRankingPacket> _parser = new MessageParser<GGCombatZoneRankingPacket>(() => new GGCombatZoneRankingPacket());
        
        public static MessageParser<GGCombatZoneRankingPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GGCombatZoneRankingPacket() { OnConstruction(); }

        partial void OnConstruction();

        private readonly Google.Protobuf.Collections.RepeatedField<TCombatZoneRankingPlayer> weekly_ = new Google.Protobuf.Collections.RepeatedField<TCombatZoneRankingPlayer>();
        public Google.Protobuf.Collections.RepeatedField<TCombatZoneRankingPlayer> Weekly { get { return weekly_; } }

        private readonly Google.Protobuf.Collections.RepeatedField<TCombatZoneRankingPlayer> general_ = new Google.Protobuf.Collections.RepeatedField<TCombatZoneRankingPlayer>();
        public Google.Protobuf.Collections.RepeatedField<TCombatZoneRankingPlayer> General { get { return general_; } }

        public GGCombatZoneRankingPacket Clone() { return new GGCombatZoneRankingPacket(this); }

        public GGCombatZoneRankingPacket(GGCombatZoneRankingPacket other) : this()
        {
            weekly_.Add(other.weekly_);
            general_.Add(other.general_);
        }

        public override bool Equals(object other) { return Equals(other as GGCombatZoneRankingPacket); }
        
        public bool Equals(GGCombatZoneRankingPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GGCombatZoneRankingPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
