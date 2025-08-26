// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GDGuildRemoveMemberPacket : IMessage<GDGuildRemoveMemberPacket>
    {
        private static readonly MessageParser<GDGuildRemoveMemberPacket> _parser = new MessageParser<GDGuildRemoveMemberPacket>(() => new GDGuildRemoveMemberPacket());
        
        public static MessageParser<GDGuildRemoveMemberPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GDGuildRemoveMemberPacket() { OnConstruction(); }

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

        public GDGuildRemoveMemberPacket Clone() { return new GDGuildRemoveMemberPacket(this); }

        public GDGuildRemoveMemberPacket(GDGuildRemoveMemberPacket other) : this()
        {
            guild_id_ = other.guild_id_;
            pid_ = other.pid_;
        }

        public override bool Equals(object other) { return Equals(other as GDGuildRemoveMemberPacket); }
        
        public bool Equals(GDGuildRemoveMemberPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GDGuildRemoveMemberPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
