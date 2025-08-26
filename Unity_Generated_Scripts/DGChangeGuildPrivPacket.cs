// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class DGChangeGuildPrivPacket : IMessage<DGChangeGuildPrivPacket>
    {
        private static readonly MessageParser<DGChangeGuildPrivPacket> _parser = new MessageParser<DGChangeGuildPrivPacket>(() => new DGChangeGuildPrivPacket());
        
        public static MessageParser<DGChangeGuildPrivPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public DGChangeGuildPrivPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint type_;
        public uint Type
        {
            get { return type_; }
            set { type_ = value; }
        }

        private int value_;
        public int Value
        {
            get { return value_; }
            set { value_ = value; }
        }

        private uint guild_id_;
        public uint GuildId
        {
            get { return guild_id_; }
            set { guild_id_ = value; }
        }

        private bool log_;
        public bool Log
        {
            get { return log_; }
            set { log_ = value; }
        }

        private uint end_time_sec_;
        public uint EndTimeSec
        {
            get { return end_time_sec_; }
            set { end_time_sec_ = value; }
        }

        public DGChangeGuildPrivPacket Clone() { return new DGChangeGuildPrivPacket(this); }

        public DGChangeGuildPrivPacket(DGChangeGuildPrivPacket other) : this()
        {
            type_ = other.type_;
            value_ = other.value_;
            guild_id_ = other.guild_id_;
            log_ = other.log_;
            end_time_sec_ = other.end_time_sec_;
        }

        public override bool Equals(object other) { return Equals(other as DGChangeGuildPrivPacket); }
        
        public bool Equals(DGChangeGuildPrivPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(DGChangeGuildPrivPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
