// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class CGForcedRewarpPacket : IMessage<CGForcedRewarpPacket>
    {
        private static readonly MessageParser<CGForcedRewarpPacket> _parser = new MessageParser<CGForcedRewarpPacket>(() => new CGForcedRewarpPacket());
        
        public static MessageParser<CGForcedRewarpPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public CGForcedRewarpPacket() { OnConstruction(); }

        partial void OnConstruction();

        private Google.Protobuf.ByteString detail_log_;
        public Google.Protobuf.ByteString DetailLog
        {
            get { return detail_log_; }
            set { detail_log_ = value; }
        }

        private int checkval_;
        public int Checkval
        {
            get { return checkval_; }
            set { checkval_ = value; }
        }

        public CGForcedRewarpPacket Clone() { return new CGForcedRewarpPacket(this); }

        public CGForcedRewarpPacket(CGForcedRewarpPacket other) : this()
        {
            detail_log_ = other.detail_log_;
            checkval_ = other.checkval_;
        }

        public override bool Equals(object other) { return Equals(other as CGForcedRewarpPacket); }
        
        public bool Equals(CGForcedRewarpPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(CGForcedRewarpPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
