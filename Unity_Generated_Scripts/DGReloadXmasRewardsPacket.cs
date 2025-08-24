// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class DGReloadXmasRewardsPacket : IMessage<DGReloadXmasRewardsPacket>
    {
        private static readonly MessageParser<DGReloadXmasRewardsPacket> _parser = new MessageParser<DGReloadXmasRewardsPacket>(() => new DGReloadXmasRewardsPacket());
        
        public static MessageParser<DGReloadXmasRewardsPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public DGReloadXmasRewardsPacket() { OnConstruction(); }

        partial void OnConstruction();

        private readonly Google.Protobuf.Collections.RepeatedField<TXmasRewards> rewards_ = new Google.Protobuf.Collections.RepeatedField<TXmasRewards>();
        public Google.Protobuf.Collections.RepeatedField<TXmasRewards> Rewards { get { return rewards_; } }

        public DGReloadXmasRewardsPacket Clone() { return new DGReloadXmasRewardsPacket(this); }

        public DGReloadXmasRewardsPacket(DGReloadXmasRewardsPacket other) : this()
        {
            rewards_.Add(other.rewards_);
        }

        public override bool Equals(object other) { return Equals(other as DGReloadXmasRewardsPacket); }
        
        public bool Equals(DGReloadXmasRewardsPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(DGReloadXmasRewardsPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
