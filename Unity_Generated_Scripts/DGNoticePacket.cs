// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class DGNoticePacket : IMessage<DGNoticePacket>
    {
        private static readonly MessageParser<DGNoticePacket> _parser = new MessageParser<DGNoticePacket>(() => new DGNoticePacket());
        
        public static MessageParser<DGNoticePacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public DGNoticePacket() { OnConstruction(); }

        partial void OnConstruction();

        private Google.Protobuf.ByteString notice_;
        public Google.Protobuf.ByteString Notice
        {
            get { return notice_; }
            set { notice_ = value; }
        }

        public DGNoticePacket Clone() { return new DGNoticePacket(this); }

        public DGNoticePacket(DGNoticePacket other) : this()
        {
            notice_ = other.notice_;
        }

        public override bool Equals(object other) { return Equals(other as DGNoticePacket); }
        
        public bool Equals(DGNoticePacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(DGNoticePacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
