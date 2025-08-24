// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GGMessengerRequestPacket : IMessage<GGMessengerRequestPacket>
    {
        private static readonly MessageParser<GGMessengerRequestPacket> _parser = new MessageParser<GGMessengerRequestPacket>(() => new GGMessengerRequestPacket());
        
        public static MessageParser<GGMessengerRequestPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GGMessengerRequestPacket() { OnConstruction(); }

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

        public GGMessengerRequestPacket Clone() { return new GGMessengerRequestPacket(this); }

        public GGMessengerRequestPacket(GGMessengerRequestPacket other) : this()
        {
            requestor_ = other.requestor_;
            target_pid_ = other.target_pid_;
        }

        public override bool Equals(object other) { return Equals(other as GGMessengerRequestPacket); }
        
        public bool Equals(GGMessengerRequestPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GGMessengerRequestPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
