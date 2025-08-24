// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GGLoginPacket : IMessage<GGLoginPacket>
    {
        private static readonly MessageParser<GGLoginPacket> _parser = new MessageParser<GGLoginPacket>(() => new GGLoginPacket());
        
        public static MessageParser<GGLoginPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GGLoginPacket() { OnConstruction(); }

        partial void OnConstruction();

        private Google.Protobuf.ByteString name_;
        public Google.Protobuf.ByteString Name
        {
            get { return name_; }
            set { name_ = value; }
        }

        private uint pid_;
        public uint Pid
        {
            get { return pid_; }
            set { pid_ = value; }
        }

        private uint empire_;
        public uint Empire
        {
            get { return empire_; }
            set { empire_ = value; }
        }

        private uint map_index_;
        public uint MapIndex
        {
            get { return map_index_; }
            set { map_index_ = value; }
        }

        private uint channel_;
        public uint Channel
        {
            get { return channel_; }
            set { channel_ = value; }
        }

        private uint language_;
        public uint Language
        {
            get { return language_; }
            set { language_ = value; }
        }

        private bool is_in_dungeon_;
        public bool IsInDungeon
        {
            get { return is_in_dungeon_; }
            set { is_in_dungeon_ = value; }
        }

        private uint race_;
        public uint Race
        {
            get { return race_; }
            set { race_ = value; }
        }

        private bool temp_login_;
        public bool TempLogin
        {
            get { return temp_login_; }
            set { temp_login_ = value; }
        }

        public GGLoginPacket Clone() { return new GGLoginPacket(this); }

        public GGLoginPacket(GGLoginPacket other) : this()
        {
            name_ = other.name_;
            pid_ = other.pid_;
            empire_ = other.empire_;
            map_index_ = other.map_index_;
            channel_ = other.channel_;
            language_ = other.language_;
            is_in_dungeon_ = other.is_in_dungeon_;
            race_ = other.race_;
            temp_login_ = other.temp_login_;
        }

        public override bool Equals(object other) { return Equals(other as GGLoginPacket); }
        
        public bool Equals(GGLoginPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GGLoginPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
