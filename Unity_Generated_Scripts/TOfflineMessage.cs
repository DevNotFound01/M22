// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class TOfflineMessage : IMessage<TOfflineMessage>
    {
        private static readonly MessageParser<TOfflineMessage> _parser = new MessageParser<TOfflineMessage>(() => new TOfflineMessage());
        
        public static MessageParser<TOfflineMessage> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public TOfflineMessage() { OnConstruction(); }

        partial void OnConstruction();

        private Google.Protobuf.ByteString sender_;
        public Google.Protobuf.ByteString Sender
        {
            get { return sender_; }
            set { sender_ = value; }
        }

        private Google.Protobuf.ByteString message_;
        public Google.Protobuf.ByteString Message
        {
            get { return message_; }
            set { message_ = value; }
        }

        private bool is_gm_;
        public bool IsGm
        {
            get { return is_gm_; }
            set { is_gm_ = value; }
        }

        public TOfflineMessage Clone() { return new TOfflineMessage(this); }

        public TOfflineMessage(TOfflineMessage other) : this()
        {
            sender_ = other.sender_;
            message_ = other.message_;
            is_gm_ = other.is_gm_;
        }

        public override bool Equals(object other) { return Equals(other as TOfflineMessage); }
        
        public bool Equals(TOfflineMessage other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(TOfflineMessage other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
