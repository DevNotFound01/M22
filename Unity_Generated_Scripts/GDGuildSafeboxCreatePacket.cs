// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GDGuildSafeboxCreatePacket : IMessage<GDGuildSafeboxCreatePacket>
    {
        private static readonly MessageParser<GDGuildSafeboxCreatePacket> _parser = new MessageParser<GDGuildSafeboxCreatePacket>(() => new GDGuildSafeboxCreatePacket());
        
        public static MessageParser<GDGuildSafeboxCreatePacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GDGuildSafeboxCreatePacket() { OnConstruction(); }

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

        public GDGuildSafeboxCreatePacket Clone() { return new GDGuildSafeboxCreatePacket(this); }

        public GDGuildSafeboxCreatePacket(GDGuildSafeboxCreatePacket other) : this()
        {
            guild_id_ = other.guild_id_;
            pid_ = other.pid_;
            name_ = other.name_;
            size_ = other.size_;
        }

        public override bool Equals(object other) { return Equals(other as GDGuildSafeboxCreatePacket); }
        
        public bool Equals(GDGuildSafeboxCreatePacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GDGuildSafeboxCreatePacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
