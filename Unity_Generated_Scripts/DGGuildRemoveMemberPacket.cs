// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class DGGuildRemoveMemberPacket : IMessage<DGGuildRemoveMemberPacket>
    {
        private static readonly MessageParser<DGGuildRemoveMemberPacket> _parser = new MessageParser<DGGuildRemoveMemberPacket>(() => new DGGuildRemoveMemberPacket());
        
        public static MessageParser<DGGuildRemoveMemberPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public DGGuildRemoveMemberPacket() { OnConstruction(); }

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

        public DGGuildRemoveMemberPacket Clone() { return new DGGuildRemoveMemberPacket(this); }

        public DGGuildRemoveMemberPacket(DGGuildRemoveMemberPacket other) : this()
        {
            guild_id_ = other.guild_id_;
            pid_ = other.pid_;
        }

        public override bool Equals(object other) { return Equals(other as DGGuildRemoveMemberPacket); }
        
        public bool Equals(DGGuildRemoveMemberPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(DGGuildRemoveMemberPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
