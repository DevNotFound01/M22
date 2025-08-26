// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class TSimplePlayer : IMessage<TSimplePlayer>
    {
        private static readonly MessageParser<TSimplePlayer> _parser = new MessageParser<TSimplePlayer>(() => new TSimplePlayer());
        
        public static MessageParser<TSimplePlayer> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public TSimplePlayer() { OnConstruction(); }

        partial void OnConstruction();

        private uint id_;
        public uint Id
        {
            get { return id_; }
            set { id_ = value; }
        }

        private Google.Protobuf.ByteString name_;
        public Google.Protobuf.ByteString Name
        {
            get { return name_; }
            set { name_ = value; }
        }

        private uint job_;
        public uint Job
        {
            get { return job_; }
            set { job_ = value; }
        }

        private uint level_;
        public uint Level
        {
            get { return level_; }
            set { level_ = value; }
        }

        private uint play_minutes_;
        public uint PlayMinutes
        {
            get { return play_minutes_; }
            set { play_minutes_ = value; }
        }

        private uint st_;
        public uint St
        {
            get { return st_; }
            set { st_ = value; }
        }

        private uint ht_;
        public uint Ht
        {
            get { return ht_; }
            set { ht_ = value; }
        }

        private uint dx_;
        public uint Dx
        {
            get { return dx_; }
            set { dx_ = value; }
        }

        private uint iq_;
        public uint Iq
        {
            get { return iq_; }
            set { iq_ = value; }
        }

        private uint main_part_;
        public uint MainPart
        {
            get { return main_part_; }
            set { main_part_ = value; }
        }

        private uint hair_part_;
        public uint HairPart
        {
            get { return hair_part_; }
            set { hair_part_ = value; }
        }

        private uint acce_part_;
        public uint AccePart
        {
            get { return acce_part_; }
            set { acce_part_ = value; }
        }

        private bool change_name_;
        public bool ChangeName
        {
            get { return change_name_; }
            set { change_name_ = value; }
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

        private int addr_;
        public int Addr
        {
            get { return addr_; }
            set { addr_ = value; }
        }

        private uint port_;
        public uint Port
        {
            get { return port_; }
            set { port_ = value; }
        }

        private uint skill_group_;
        public uint SkillGroup
        {
            get { return skill_group_; }
            set { skill_group_ = value; }
        }

        private uint guild_id_;
        public uint GuildId
        {
            get { return guild_id_; }
            set { guild_id_ = value; }
        }

        private Google.Protobuf.ByteString guild_name_;
        public Google.Protobuf.ByteString GuildName
        {
            get { return guild_name_; }
            set { guild_name_ = value; }
        }

        private uint hair_base_part_;
        public uint HairBasePart
        {
            get { return hair_base_part_; }
            set { hair_base_part_ = value; }
        }

        private uint last_playtime_;
        public uint LastPlaytime
        {
            get { return last_playtime_; }
            set { last_playtime_ = value; }
        }

        public TSimplePlayer Clone() { return new TSimplePlayer(this); }

        public TSimplePlayer(TSimplePlayer other) : this()
        {
            id_ = other.id_;
            name_ = other.name_;
            job_ = other.job_;
            level_ = other.level_;
            play_minutes_ = other.play_minutes_;
            st_ = other.st_;
            ht_ = other.ht_;
            dx_ = other.dx_;
            iq_ = other.iq_;
            main_part_ = other.main_part_;
            hair_part_ = other.hair_part_;
            acce_part_ = other.acce_part_;
            change_name_ = other.change_name_;
            x_ = other.x_;
            y_ = other.y_;
            addr_ = other.addr_;
            port_ = other.port_;
            skill_group_ = other.skill_group_;
            guild_id_ = other.guild_id_;
            guild_name_ = other.guild_name_;
            hair_base_part_ = other.hair_base_part_;
            last_playtime_ = other.last_playtime_;
        }

        public override bool Equals(object other) { return Equals(other as TSimplePlayer); }
        
        public bool Equals(TSimplePlayer other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(TSimplePlayer other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
