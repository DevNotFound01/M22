// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GDRequestGuildPrivPacket : IMessage<GDRequestGuildPrivPacket>
    {
        private static readonly MessageParser<GDRequestGuildPrivPacket> _parser = new MessageParser<GDRequestGuildPrivPacket>(() => new GDRequestGuildPrivPacket());
        
        public static MessageParser<GDRequestGuildPrivPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GDRequestGuildPrivPacket() { OnConstruction(); }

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

        private uint duration_sec_;
        public uint DurationSec
        {
            get { return duration_sec_; }
            set { duration_sec_ = value; }
        }

        public GDRequestGuildPrivPacket Clone() { return new GDRequestGuildPrivPacket(this); }

        public GDRequestGuildPrivPacket(GDRequestGuildPrivPacket other) : this()
        {
            type_ = other.type_;
            value_ = other.value_;
            guild_id_ = other.guild_id_;
            duration_sec_ = other.duration_sec_;
        }

        public override bool Equals(object other) { return Equals(other as GDRequestGuildPrivPacket); }
        
        public bool Equals(GDRequestGuildPrivPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GDRequestGuildPrivPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
