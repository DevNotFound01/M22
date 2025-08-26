// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GDGuildSafeboxTakePacket : IMessage<GDGuildSafeboxTakePacket>
    {
        private static readonly MessageParser<GDGuildSafeboxTakePacket> _parser = new MessageParser<GDGuildSafeboxTakePacket>(() => new GDGuildSafeboxTakePacket());
        
        public static MessageParser<GDGuildSafeboxTakePacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GDGuildSafeboxTakePacket() { OnConstruction(); }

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

        private Google.Protobuf.ByteString player_name_;
        public Google.Protobuf.ByteString PlayerName
        {
            get { return player_name_; }
            set { player_name_ = value; }
        }

        private uint source_pos_;
        public uint SourcePos
        {
            get { return source_pos_; }
            set { source_pos_ = value; }
        }

        private TItemPos target_pos_;
        public TItemPos TargetPos
        {
            get { return target_pos_; }
            set { target_pos_ = value; }
        }

        public GDGuildSafeboxTakePacket Clone() { return new GDGuildSafeboxTakePacket(this); }

        public GDGuildSafeboxTakePacket(GDGuildSafeboxTakePacket other) : this()
        {
            guild_id_ = other.guild_id_;
            pid_ = other.pid_;
            player_name_ = other.player_name_;
            source_pos_ = other.source_pos_;
            target_pos_ = other.target_pos_;
        }

        public override bool Equals(object other) { return Equals(other as GDGuildSafeboxTakePacket); }
        
        public bool Equals(GDGuildSafeboxTakePacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GDGuildSafeboxTakePacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
