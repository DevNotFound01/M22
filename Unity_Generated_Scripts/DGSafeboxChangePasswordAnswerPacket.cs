// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class DGSafeboxChangePasswordAnswerPacket : IMessage<DGSafeboxChangePasswordAnswerPacket>
    {
        private static readonly MessageParser<DGSafeboxChangePasswordAnswerPacket> _parser = new MessageParser<DGSafeboxChangePasswordAnswerPacket>(() => new DGSafeboxChangePasswordAnswerPacket());
        
        public static MessageParser<DGSafeboxChangePasswordAnswerPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public DGSafeboxChangePasswordAnswerPacket() { OnConstruction(); }

        partial void OnConstruction();

        private bool flag_;
        public bool Flag
        {
            get { return flag_; }
            set { flag_ = value; }
        }

        public DGSafeboxChangePasswordAnswerPacket Clone() { return new DGSafeboxChangePasswordAnswerPacket(this); }

        public DGSafeboxChangePasswordAnswerPacket(DGSafeboxChangePasswordAnswerPacket other) : this()
        {
            flag_ = other.flag_;
        }

        public override bool Equals(object other) { return Equals(other as DGSafeboxChangePasswordAnswerPacket); }
        
        public bool Equals(DGSafeboxChangePasswordAnswerPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(DGSafeboxChangePasswordAnswerPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
