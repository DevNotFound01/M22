// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCMainCharacterPacket : IMessage<GCMainCharacterPacket>
    {
        private static readonly MessageParser<GCMainCharacterPacket> _parser = new MessageParser<GCMainCharacterPacket>(() => new GCMainCharacterPacket());
        
        public static MessageParser<GCMainCharacterPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCMainCharacterPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint vid_;
        public uint Vid
        {
            get { return vid_; }
            set { vid_ = value; }
        }

        private uint race_num_;
        public uint RaceNum
        {
            get { return race_num_; }
            set { race_num_ = value; }
        }

        private Google.Protobuf.ByteString chr_name_;
        public Google.Protobuf.ByteString ChrName
        {
            get { return chr_name_; }
            set { chr_name_ = value; }
        }

        private Google.Protobuf.ByteString bgm_name_;
        public Google.Protobuf.ByteString BgmName
        {
            get { return bgm_name_; }
            set { bgm_name_ = value; }
        }

        private float bgm_vol_;
        public float BgmVol
        {
            get { return bgm_vol_; }
            set { bgm_vol_ = value; }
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

        private uint empire_;
        public uint Empire
        {
            get { return empire_; }
            set { empire_ = value; }
        }

        private uint skill_group_;
        public uint SkillGroup
        {
            get { return skill_group_; }
            set { skill_group_ = value; }
        }

        public GCMainCharacterPacket Clone() { return new GCMainCharacterPacket(this); }

        public GCMainCharacterPacket(GCMainCharacterPacket other) : this()
        {
            vid_ = other.vid_;
            race_num_ = other.race_num_;
            chr_name_ = other.chr_name_;
            bgm_name_ = other.bgm_name_;
            bgm_vol_ = other.bgm_vol_;
            x_ = other.x_;
            y_ = other.y_;
            z_ = other.z_;
            empire_ = other.empire_;
            skill_group_ = other.skill_group_;
        }

        public override bool Equals(object other) { return Equals(other as GCMainCharacterPacket); }
        
        public bool Equals(GCMainCharacterPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCMainCharacterPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
