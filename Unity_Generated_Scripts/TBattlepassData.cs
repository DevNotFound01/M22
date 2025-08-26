// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class TBattlepassData : IMessage<TBattlepassData>
    {
        private static readonly MessageParser<TBattlepassData> _parser = new MessageParser<TBattlepassData>(() => new TBattlepassData());
        
        public static MessageParser<TBattlepassData> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public TBattlepassData() { OnConstruction(); }

        partial void OnConstruction();

        private int progress_;
        public int Progress
        {
            get { return progress_; }
            set { progress_ = value; }
        }

        private Google.Protobuf.ByteString name_;
        public Google.Protobuf.ByteString Name
        {
            get { return name_; }
            set { name_ = value; }
        }

        private Google.Protobuf.ByteString task_;
        public Google.Protobuf.ByteString Task
        {
            get { return task_; }
            set { task_ = value; }
        }

        private uint reward_vnum_;
        public uint RewardVnum
        {
            get { return reward_vnum_; }
            set { reward_vnum_ = value; }
        }

        private uint reward_count_;
        public uint RewardCount
        {
            get { return reward_count_; }
            set { reward_count_ = value; }
        }

        public TBattlepassData Clone() { return new TBattlepassData(this); }

        public TBattlepassData(TBattlepassData other) : this()
        {
            progress_ = other.progress_;
            name_ = other.name_;
            task_ = other.task_;
            reward_vnum_ = other.reward_vnum_;
            reward_count_ = other.reward_count_;
        }

        public override bool Equals(object other) { return Equals(other as TBattlepassData); }
        
        public bool Equals(TBattlepassData other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(TBattlepassData other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
