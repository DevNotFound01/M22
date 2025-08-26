// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class DGGuildChangeGradePacket : IMessage<DGGuildChangeGradePacket>
    {
        private static readonly MessageParser<DGGuildChangeGradePacket> _parser = new MessageParser<DGGuildChangeGradePacket>(() => new DGGuildChangeGradePacket());
        
        public static MessageParser<DGGuildChangeGradePacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public DGGuildChangeGradePacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint guild_id_;
        public uint GuildId
        {
            get { return guild_id_; }
            set { guild_id_ = value; }
        }

        private uint grade_;
        public uint Grade
        {
            get { return grade_; }
            set { grade_ = value; }
        }

        public DGGuildChangeGradePacket Clone() { return new DGGuildChangeGradePacket(this); }

        public DGGuildChangeGradePacket(DGGuildChangeGradePacket other) : this()
        {
            guild_id_ = other.guild_id_;
            grade_ = other.grade_;
        }

        public override bool Equals(object other) { return Equals(other as DGGuildChangeGradePacket); }
        
        public bool Equals(DGGuildChangeGradePacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(DGGuildChangeGradePacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
