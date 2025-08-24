// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GDGuildSafeboxSizePacket : IMessage<GDGuildSafeboxSizePacket>
    {
        private static readonly MessageParser<GDGuildSafeboxSizePacket> _parser = new MessageParser<GDGuildSafeboxSizePacket>(() => new GDGuildSafeboxSizePacket());
        
        public static MessageParser<GDGuildSafeboxSizePacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GDGuildSafeboxSizePacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint guild_id_;
        public uint GuildId
        {
            get { return guild_id_; }
            set { guild_id_ = value; }
        }

        private uint pid_;
        public uint Pid
        {
            get { return pid_; }
            set { pid_ = value; }
        }

        private Google.Protobuf.ByteString name_;
        public Google.Protobuf.ByteString Name
        {
            get { return name_; }
            set { name_ = value; }
        }

        private uint size_;
        public uint Size
        {
            get { return size_; }
            set { size_ = value; }
        }

        public GDGuildSafeboxSizePacket Clone() { return new GDGuildSafeboxSizePacket(this); }

        public GDGuildSafeboxSizePacket(GDGuildSafeboxSizePacket other) : this()
        {
            guild_id_ = other.guild_id_;
            pid_ = other.pid_;
            name_ = other.name_;
            size_ = other.size_;
        }

        public override bool Equals(object other) { return Equals(other as GDGuildSafeboxSizePacket); }
        
        public bool Equals(GDGuildSafeboxSizePacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GDGuildSafeboxSizePacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
