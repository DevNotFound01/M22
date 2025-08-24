// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GGMessengerRequestFailPacket : IMessage<GGMessengerRequestFailPacket>
    {
        private static readonly MessageParser<GGMessengerRequestFailPacket> _parser = new MessageParser<GGMessengerRequestFailPacket>(() => new GGMessengerRequestFailPacket());
        
        public static MessageParser<GGMessengerRequestFailPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GGMessengerRequestFailPacket() { OnConstruction(); }

        partial void OnConstruction();

        private Google.Protobuf.ByteString requestor_;
        public Google.Protobuf.ByteString Requestor
        {
            get { return requestor_; }
            set { requestor_ = value; }
        }

        private uint target_pid_;
        public uint TargetPid
        {
            get { return target_pid_; }
            set { target_pid_ = value; }
        }

        public GGMessengerRequestFailPacket Clone() { return new GGMessengerRequestFailPacket(this); }

        public GGMessengerRequestFailPacket(GGMessengerRequestFailPacket other) : this()
        {
            requestor_ = other.requestor_;
            target_pid_ = other.target_pid_;
        }

        public override bool Equals(object other) { return Equals(other as GGMessengerRequestFailPacket); }
        
        public bool Equals(GGMessengerRequestFailPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GGMessengerRequestFailPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
