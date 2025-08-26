// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCCombatZoneRankingDataPacket : IMessage<GCCombatZoneRankingDataPacket>
    {
        private static readonly MessageParser<GCCombatZoneRankingDataPacket> _parser = new MessageParser<GCCombatZoneRankingDataPacket>(() => new GCCombatZoneRankingDataPacket());
        
        public static MessageParser<GCCombatZoneRankingDataPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCCombatZoneRankingDataPacket() { OnConstruction(); }

        partial void OnConstruction();

        private readonly Google.Protobuf.Collections.RepeatedField<TCombatZoneRankingPlayer> data_ = new Google.Protobuf.Collections.RepeatedField<TCombatZoneRankingPlayer>();
        public Google.Protobuf.Collections.RepeatedField<TCombatZoneRankingPlayer> Data { get { return data_; } }

        public GCCombatZoneRankingDataPacket Clone() { return new GCCombatZoneRankingDataPacket(this); }

        public GCCombatZoneRankingDataPacket(GCCombatZoneRankingDataPacket other) : this()
        {
            data_.Add(other.data_);
        }

        public override bool Equals(object other) { return Equals(other as GCCombatZoneRankingDataPacket); }
        
        public bool Equals(GCCombatZoneRankingDataPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCCombatZoneRankingDataPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
