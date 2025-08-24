// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCGuildGradeAuthPacket : IMessage<GCGuildGradeAuthPacket>
    {
        private static readonly MessageParser<GCGuildGradeAuthPacket> _parser = new MessageParser<GCGuildGradeAuthPacket>(() => new GCGuildGradeAuthPacket());
        
        public static MessageParser<GCGuildGradeAuthPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCGuildGradeAuthPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint index_;
        public uint Index
        {
            get { return index_; }
            set { index_ = value; }
        }

        private uint auth_flag_;
        public uint AuthFlag
        {
            get { return auth_flag_; }
            set { auth_flag_ = value; }
        }

        public GCGuildGradeAuthPacket Clone() { return new GCGuildGradeAuthPacket(this); }

        public GCGuildGradeAuthPacket(GCGuildGradeAuthPacket other) : this()
        {
            index_ = other.index_;
            auth_flag_ = other.auth_flag_;
        }

        public override bool Equals(object other) { return Equals(other as GCGuildGradeAuthPacket); }
        
        public bool Equals(GCGuildGradeAuthPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCGuildGradeAuthPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
