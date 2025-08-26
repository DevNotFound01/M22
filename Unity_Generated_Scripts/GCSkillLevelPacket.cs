// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCSkillLevelPacket : IMessage<GCSkillLevelPacket>
    {
        private static readonly MessageParser<GCSkillLevelPacket> _parser = new MessageParser<GCSkillLevelPacket>(() => new GCSkillLevelPacket());
        
        public static MessageParser<GCSkillLevelPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCSkillLevelPacket() { OnConstruction(); }

        partial void OnConstruction();

        private readonly Google.Protobuf.Collections.RepeatedField<TPlayerSkill> levels_ = new Google.Protobuf.Collections.RepeatedField<TPlayerSkill>();
        public Google.Protobuf.Collections.RepeatedField<TPlayerSkill> Levels { get { return levels_; } }

        public GCSkillLevelPacket Clone() { return new GCSkillLevelPacket(this); }

        public GCSkillLevelPacket(GCSkillLevelPacket other) : this()
        {
            levels_.Add(other.levels_);
        }

        public override bool Equals(object other) { return Equals(other as GCSkillLevelPacket); }
        
        public bool Equals(GCSkillLevelPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCSkillLevelPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
