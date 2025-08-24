// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GGWhisperManagerAddPacket : IMessage<GGWhisperManagerAddPacket>
    {
        private static readonly MessageParser<GGWhisperManagerAddPacket> _parser = new MessageParser<GGWhisperManagerAddPacket>(() => new GGWhisperManagerAddPacket());
        
        public static MessageParser<GGWhisperManagerAddPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GGWhisperManagerAddPacket() { OnConstruction(); }

        partial void OnConstruction();

        private Google.Protobuf.ByteString sender_name_;
        public Google.Protobuf.ByteString SenderName
        {
            get { return sender_name_; }
            set { sender_name_ = value; }
        }

        private uint sender_pid_;
        public uint SenderPid
        {
            get { return sender_pid_; }
            set { sender_pid_ = value; }
        }

        private Google.Protobuf.ByteString receiver_name_;
        public Google.Protobuf.ByteString ReceiverName
        {
            get { return receiver_name_; }
            set { receiver_name_ = value; }
        }

        private uint receiver_pid_;
        public uint ReceiverPid
        {
            get { return receiver_pid_; }
            set { receiver_pid_ = value; }
        }

        private Google.Protobuf.ByteString message_;
        public Google.Protobuf.ByteString Message
        {
            get { return message_; }
            set { message_ = value; }
        }

        public GGWhisperManagerAddPacket Clone() { return new GGWhisperManagerAddPacket(this); }

        public GGWhisperManagerAddPacket(GGWhisperManagerAddPacket other) : this()
        {
            sender_name_ = other.sender_name_;
            sender_pid_ = other.sender_pid_;
            receiver_name_ = other.receiver_name_;
            receiver_pid_ = other.receiver_pid_;
            message_ = other.message_;
        }

        public override bool Equals(object other) { return Equals(other as GGWhisperManagerAddPacket); }
        
        public bool Equals(GGWhisperManagerAddPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GGWhisperManagerAddPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
