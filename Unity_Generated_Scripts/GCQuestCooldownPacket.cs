// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCQuestCooldownPacket : IMessage<GCQuestCooldownPacket>
    {
        private static readonly MessageParser<GCQuestCooldownPacket> _parser = new MessageParser<GCQuestCooldownPacket>(() => new GCQuestCooldownPacket());
        
        public static MessageParser<GCQuestCooldownPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCQuestCooldownPacket() { OnConstruction(); }

        partial void OnConstruction();

        private int cooldown_;
        public int Cooldown
        {
            get { return cooldown_; }
            set { cooldown_ = value; }
        }

        private int done_;
        public int Done
        {
            get { return done_; }
            set { done_ = value; }
        }

        private int time_;
        public int Time
        {
            get { return time_; }
            set { time_ = value; }
        }

        private int damage_;
        public int Damage
        {
            get { return damage_; }
            set { damage_ = value; }
        }

        private Google.Protobuf.ByteString name_;
        public Google.Protobuf.ByteString Name
        {
            get { return name_; }
            set { name_ = value; }
        }

        private readonly Google.Protobuf.Collections.RepeatedField<Cooldown> datas_ = new Google.Protobuf.Collections.RepeatedField<Cooldown>();
        public Google.Protobuf.Collections.RepeatedField<Cooldown> Datas { get { return datas_; } }

        public GCQuestCooldownPacket Clone() { return new GCQuestCooldownPacket(this); }

        public GCQuestCooldownPacket(GCQuestCooldownPacket other) : this()
        {
            cooldown_ = other.cooldown_;
            done_ = other.done_;
            time_ = other.time_;
            damage_ = other.damage_;
            name_ = other.name_;
            datas_.Add(other.datas_);
        }

        public override bool Equals(object other) { return Equals(other as GCQuestCooldownPacket); }
        
        public bool Equals(GCQuestCooldownPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCQuestCooldownPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
