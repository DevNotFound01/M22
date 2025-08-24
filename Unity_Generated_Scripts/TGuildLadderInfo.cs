// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class TGuildLadderInfo : IMessage<TGuildLadderInfo>
    {
        private static readonly MessageParser<TGuildLadderInfo> _parser = new MessageParser<TGuildLadderInfo>(() => new TGuildLadderInfo());
        
        public static MessageParser<TGuildLadderInfo> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public TGuildLadderInfo() { OnConstruction(); }

        partial void OnConstruction();

        private Google.Protobuf.ByteString name_;
        public Google.Protobuf.ByteString Name
        {
            get { return name_; }
            set { name_ = value; }
        }

        private uint level_;
        public uint Level
        {
            get { return level_; }
            set { level_ = value; }
        }

        private uint ladder_points_;
        public uint LadderPoints
        {
            get { return ladder_points_; }
            set { ladder_points_ = value; }
        }

        private uint min_member_;
        public uint MinMember
        {
            get { return min_member_; }
            set { min_member_ = value; }
        }

        private uint max_member_;
        public uint MaxMember
        {
            get { return max_member_; }
            set { max_member_ = value; }
        }

        public TGuildLadderInfo Clone() { return new TGuildLadderInfo(this); }

        public TGuildLadderInfo(TGuildLadderInfo other) : this()
        {
            name_ = other.name_;
            level_ = other.level_;
            ladder_points_ = other.ladder_points_;
            min_member_ = other.min_member_;
            max_member_ = other.max_member_;
        }

        public override bool Equals(object other) { return Equals(other as TGuildLadderInfo); }
        
        public bool Equals(TGuildLadderInfo other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(TGuildLadderInfo other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
