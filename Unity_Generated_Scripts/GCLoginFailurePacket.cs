// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCLoginFailurePacket : IMessage<GCLoginFailurePacket>
    {
        private static readonly MessageParser<GCLoginFailurePacket> _parser = new MessageParser<GCLoginFailurePacket>(() => new GCLoginFailurePacket());
        
        public static MessageParser<GCLoginFailurePacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCLoginFailurePacket() { OnConstruction(); }

        partial void OnConstruction();

        private Google.Protobuf.ByteString status_;
        public Google.Protobuf.ByteString Status
        {
            get { return status_; }
            set { status_ = value; }
        }

        private int data_;
        public int Data
        {
            get { return data_; }
            set { data_ = value; }
        }

        public GCLoginFailurePacket Clone() { return new GCLoginFailurePacket(this); }

        public GCLoginFailurePacket(GCLoginFailurePacket other) : this()
        {
            status_ = other.status_;
            data_ = other.data_;
        }

        public override bool Equals(object other) { return Equals(other as GCLoginFailurePacket); }
        
        public bool Equals(GCLoginFailurePacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCLoginFailurePacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
