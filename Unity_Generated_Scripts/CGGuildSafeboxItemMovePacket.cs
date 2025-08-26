// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class CGGuildSafeboxItemMovePacket : IMessage<CGGuildSafeboxItemMovePacket>
    {
        private static readonly MessageParser<CGGuildSafeboxItemMovePacket> _parser = new MessageParser<CGGuildSafeboxItemMovePacket>(() => new CGGuildSafeboxItemMovePacket());
        
        public static MessageParser<CGGuildSafeboxItemMovePacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public CGGuildSafeboxItemMovePacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint source_pos_;
        public uint SourcePos
        {
            get { return source_pos_; }
            set { source_pos_ = value; }
        }

        private uint target_pos_;
        public uint TargetPos
        {
            get { return target_pos_; }
            set { target_pos_ = value; }
        }

        private uint count_;
        public uint Count
        {
            get { return count_; }
            set { count_ = value; }
        }

        public CGGuildSafeboxItemMovePacket Clone() { return new CGGuildSafeboxItemMovePacket(this); }

        public CGGuildSafeboxItemMovePacket(CGGuildSafeboxItemMovePacket other) : this()
        {
            source_pos_ = other.source_pos_;
            target_pos_ = other.target_pos_;
            count_ = other.count_;
        }

        public override bool Equals(object other) { return Equals(other as CGGuildSafeboxItemMovePacket); }
        
        public bool Equals(CGGuildSafeboxItemMovePacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(CGGuildSafeboxItemMovePacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
