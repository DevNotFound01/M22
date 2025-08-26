// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCSkillMotionPacket : IMessage<GCSkillMotionPacket>
    {
        private static readonly MessageParser<GCSkillMotionPacket> _parser = new MessageParser<GCSkillMotionPacket>(() => new GCSkillMotionPacket());
        
        public static MessageParser<GCSkillMotionPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCSkillMotionPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint vid_;
        public uint Vid
        {
            get { return vid_; }
            set { vid_ = value; }
        }

        private int x_;
        public int X
        {
            get { return x_; }
            set { x_ = value; }
        }

        private int y_;
        public int Y
        {
            get { return y_; }
            set { y_ = value; }
        }

        private int rotation_;
        public int Rotation
        {
            get { return rotation_; }
            set { rotation_ = value; }
        }

        private uint time_;
        public uint Time
        {
            get { return time_; }
            set { time_ = value; }
        }

        private uint skill_vnum_;
        public uint SkillVnum
        {
            get { return skill_vnum_; }
            set { skill_vnum_ = value; }
        }

        private uint skill_level_;
        public uint SkillLevel
        {
            get { return skill_level_; }
            set { skill_level_ = value; }
        }

        private uint skill_grade_;
        public uint SkillGrade
        {
            get { return skill_grade_; }
            set { skill_grade_ = value; }
        }

        public GCSkillMotionPacket Clone() { return new GCSkillMotionPacket(this); }

        public GCSkillMotionPacket(GCSkillMotionPacket other) : this()
        {
            vid_ = other.vid_;
            x_ = other.x_;
            y_ = other.y_;
            rotation_ = other.rotation_;
            time_ = other.time_;
            skill_vnum_ = other.skill_vnum_;
            skill_level_ = other.skill_level_;
            skill_grade_ = other.skill_grade_;
        }

        public override bool Equals(object other) { return Equals(other as GCSkillMotionPacket); }
        
        public bool Equals(GCSkillMotionPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCSkillMotionPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
