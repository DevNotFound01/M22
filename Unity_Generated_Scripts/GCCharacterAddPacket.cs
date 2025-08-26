// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCCharacterAddPacket : IMessage<GCCharacterAddPacket>
    {
        private static readonly MessageParser<GCCharacterAddPacket> _parser = new MessageParser<GCCharacterAddPacket>(() => new GCCharacterAddPacket());
        
        public static MessageParser<GCCharacterAddPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCCharacterAddPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint flag_;
        public uint Flag
        {
            get { return flag_; }
            set { flag_ = value; }
        }

        private uint color_;
        public uint Color
        {
            get { return color_; }
            set { color_ = value; }
        }

        private uint vid_;
        public uint Vid
        {
            get { return vid_; }
            set { vid_ = value; }
        }

        private uint level_;
        public uint Level
        {
            get { return level_; }
            set { level_ = value; }
        }

        private uint ai_flag_;
        public uint AiFlag
        {
            get { return ai_flag_; }
            set { ai_flag_ = value; }
        }

        private float angle_;
        public float Angle
        {
            get { return angle_; }
            set { angle_ = value; }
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

        private int z_;
        public int Z
        {
            get { return z_; }
            set { z_ = value; }
        }

        private uint type_;
        public uint Type
        {
            get { return type_; }
            set { type_ = value; }
        }

        private uint race_num_;
        public uint RaceNum
        {
            get { return race_num_; }
            set { race_num_ = value; }
        }

        private uint moving_speed_;
        public uint MovingSpeed
        {
            get { return moving_speed_; }
            set { moving_speed_ = value; }
        }

        private uint attack_speed_;
        public uint AttackSpeed
        {
            get { return attack_speed_; }
            set { attack_speed_ = value; }
        }

        private uint state_flag_;
        public uint StateFlag
        {
            get { return state_flag_; }
            set { state_flag_ = value; }
        }

        private readonly Google.Protobuf.Collections.RepeatedField<uint> affect_flags_ = new Google.Protobuf.Collections.RepeatedField<uint>();
        public Google.Protobuf.Collections.RepeatedField<uint> AffectFlags { get { return affect_flags_; } }

        private readonly Google.Protobuf.Collections.RepeatedField<AffectColor> affect_colors_ = new Google.Protobuf.Collections.RepeatedField<AffectColor>();
        public Google.Protobuf.Collections.RepeatedField<AffectColor> AffectColors { get { return affect_colors_; } }

        private readonly Google.Protobuf.Collections.RepeatedField<uint> toggle_shining_flags_ = new Google.Protobuf.Collections.RepeatedField<uint>();
        public Google.Protobuf.Collections.RepeatedField<uint> ToggleShiningFlags { get { return toggle_shining_flags_; } }

        public GCCharacterAddPacket Clone() { return new GCCharacterAddPacket(this); }

        public GCCharacterAddPacket(GCCharacterAddPacket other) : this()
        {
            flag_ = other.flag_;
            color_ = other.color_;
            vid_ = other.vid_;
            level_ = other.level_;
            ai_flag_ = other.ai_flag_;
            angle_ = other.angle_;
            x_ = other.x_;
            y_ = other.y_;
            z_ = other.z_;
            type_ = other.type_;
            race_num_ = other.race_num_;
            moving_speed_ = other.moving_speed_;
            attack_speed_ = other.attack_speed_;
            state_flag_ = other.state_flag_;
            affect_flags_.Add(other.affect_flags_);
            affect_colors_.Add(other.affect_colors_);
            toggle_shining_flags_.Add(other.toggle_shining_flags_);
        }

        public override bool Equals(object other) { return Equals(other as GCCharacterAddPacket); }
        
        public bool Equals(GCCharacterAddPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCCharacterAddPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
