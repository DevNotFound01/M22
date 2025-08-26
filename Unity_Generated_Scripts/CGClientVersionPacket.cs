// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class CGClientVersionPacket : IMessage<CGClientVersionPacket>
    {
        private static readonly MessageParser<CGClientVersionPacket> _parser = new MessageParser<CGClientVersionPacket>(() => new CGClientVersionPacket());
        
        public static MessageParser<CGClientVersionPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public CGClientVersionPacket() { OnConstruction(); }

        partial void OnConstruction();

        private Google.Protobuf.ByteString filename_;
        public Google.Protobuf.ByteString Filename
        {
            get { return filename_; }
            set { filename_ = value; }
        }

        private Google.Protobuf.ByteString timestamp_;
        public Google.Protobuf.ByteString Timestamp
        {
            get { return timestamp_; }
            set { timestamp_ = value; }
        }

        public CGClientVersionPacket Clone() { return new CGClientVersionPacket(this); }

        public CGClientVersionPacket(CGClientVersionPacket other) : this()
        {
            filename_ = other.filename_;
            timestamp_ = other.timestamp_;
        }

        public override bool Equals(object other) { return Equals(other as CGClientVersionPacket); }
        
        public bool Equals(CGClientVersionPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(CGClientVersionPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
